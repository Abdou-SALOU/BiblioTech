using Gestion_Bibliotheque.Helpers;
using Gestion_Bibliotheque.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace Gestion_Bibliotheque.Controllers
{
    [Authorize(Roles = "Bibliothecaire")]
    public class MembreController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 10;

        public MembreController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Liste(string? recherche, string? sortBy, string? sortDir, int page = 1)
        {
            ViewBag.Recherche = recherche;
            ViewBag.SortBy    = sortBy  ?? "nom";
            ViewBag.SortDir   = sortDir ?? "asc";
            ViewBag.PaginationAction     = nameof(Liste);
            ViewBag.PaginationRouteExtra = new Dictionary<string, string?>
            {
                ["recherche"] = recherche, ["sortBy"] = sortBy, ["sortDir"] = sortDir
            };

            IQueryable<Membre> q = _context.Membres;

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                var pattern = $"%{recherche}%";
                q = q.Where(m =>
                    EF.Functions.Like(m.Nom, pattern) ||
                    EF.Functions.Like(m.Prenom, pattern) ||
                    EF.Functions.Like(m.Email, pattern));
            }

            q = (sortBy, sortDir) switch
            {
                ("prenom", "desc") => q.OrderByDescending(m => m.Prenom),
                ("prenom", _)      => q.OrderBy(m => m.Prenom),
                ("email",  "desc") => q.OrderByDescending(m => m.Email),
                ("email",  _)      => q.OrderBy(m => m.Email),
                ("nom",    "desc") => q.OrderByDescending(m => m.Nom),
                _                  => q.OrderBy(m => m.Nom),
            };

            var totalCount = await q.CountAsync();
            var items = await q
                .Skip((page - 1) * PageSize).Take(PageSize)
                .Include(m => m.Emprunts)
                .AsSplitQuery()
                .AsNoTracking()
                .ToListAsync();

            var paged = new PaginatedList<Membre>(items, totalCount, page, PageSize);
            return View(paged);
        }

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Membre membre)
        {
            if (!ModelState.IsValid) return View(membre);
            _context.Add(membre);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Membre ajouté avec succès.";
            return RedirectToAction(nameof(Liste));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var membre = await _context.Membres.FindAsync(id);
            if (membre == null) return NotFound();
            return View(membre);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Membre membre)
        {
            if (id != membre.Id) return NotFound();
            if (!ModelState.IsValid) return View(membre);
            try { _context.Update(membre); await _context.SaveChangesAsync(); TempData["Success"] = "Membre modifié avec succès."; }
            catch (DbUpdateConcurrencyException) { if (!_context.Membres.Any(m => m.Id == id)) return NotFound(); throw; }
            return RedirectToAction(nameof(Liste));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var membre = await _context.Membres.Include(m => m.Emprunts).FirstOrDefaultAsync(m => m.Id == id);
            if (membre == null) return NotFound();
            return View(membre);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var membre = await _context.Membres.Include(m => m.Emprunts).FirstOrDefaultAsync(m => m.Id == id);
            if (membre == null) return RedirectToAction(nameof(Liste));
            if (membre.Emprunts.Any(e => e.DateRetour == null))
            {
                TempData["Error"] = $"Impossible de supprimer « {membre.Prenom} {membre.Nom} » : il a des emprunts en cours. Enregistrez les retours d'abord.";
                return RedirectToAction(nameof(Delete), new { id });
            }
            _context.Membres.Remove(membre);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Membre supprimé avec succès.";
            return RedirectToAction(nameof(Liste));
        }

        public async Task<IActionResult> ExportCsv(string? recherche)
        {
            IQueryable<Membre> query = _context.Membres;

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                var pattern = $"%{recherche}%";
                query = query.Where(m =>
                    EF.Functions.Like(m.Nom, pattern) ||
                    EF.Functions.Like(m.Prenom, pattern) ||
                    EF.Functions.Like(m.Email, pattern));
            }

            var membres = await query
                .OrderBy(m => m.Nom)
                .Include(m => m.Emprunts)
                .AsSplitQuery()
                .AsNoTracking()
                .ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("Id;Nom;Prénom;Email;Téléphone;Total Emprunts;En cours");
            foreach (var m in membres)
                sb.AppendLine($"{m.Id};\"{m.Nom}\";\"{m.Prenom}\";{m.Email};{m.Telephone};{m.Emprunts.Count};{m.Emprunts.Count(e => e.DateRetour == null)}");

            var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            return File(bytes, "text/csv", $"membres_{DateTime.Today:yyyyMMdd}.csv");
        }
    }
}
