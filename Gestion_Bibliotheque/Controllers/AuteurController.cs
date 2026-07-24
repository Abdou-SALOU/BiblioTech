using Gestion_Bibliotheque.Helpers;
using Gestion_Bibliotheque.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace Gestion_Bibliotheque.Controllers
{
    [Authorize(Roles = "Bibliothecaire")]
    public class AuteurController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 10;

        public AuteurController(ApplicationDbContext context)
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

            IQueryable<Auteur> q = _context.Auteurs;

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                var pattern = $"%{recherche}%";
                q = q.Where(a =>
                    EF.Functions.Like(a.Nom, pattern) ||
                    EF.Functions.Like(a.Prenom, pattern) ||
                    EF.Functions.Like(a.Nationalite, pattern));
            }

            q = (sortBy, sortDir) switch
            {
                ("prenom",      "desc") => q.OrderByDescending(a => a.Prenom),
                ("prenom",      _)      => q.OrderBy(a => a.Prenom),
                ("nationalite", "desc") => q.OrderByDescending(a => a.Nationalite),
                ("nationalite", _)      => q.OrderBy(a => a.Nationalite),
                ("oeuvres",     "desc") => q.OrderByDescending(a => a.Livres.Count),
                ("oeuvres",     _)      => q.OrderBy(a => a.Livres.Count),
                ("nom",         "desc") => q.OrderByDescending(a => a.Nom),
                _                       => q.OrderBy(a => a.Nom),
            };

            var totalCount = await q.CountAsync();
            var items = await q
                .Skip((page - 1) * PageSize).Take(PageSize)
                .Include(a => a.Livres)
                .AsSplitQuery()
                .AsNoTracking()
                .ToListAsync();

            var paged = new PaginatedList<Auteur>(items, totalCount, page, PageSize);
            return View(paged);
        }

        public async Task<IActionResult> ExportCsv(string? recherche)
        {
            IQueryable<Auteur> q = _context.Auteurs.Include(a => a.Livres);
            if (!string.IsNullOrWhiteSpace(recherche))
            {
                var pattern = $"%{recherche}%";
                q = q.Where(a =>
                    EF.Functions.Like(a.Nom, pattern) ||
                    EF.Functions.Like(a.Prenom, pattern) ||
                    EF.Functions.Like(a.Nationalite, pattern));
            }
            var auteurs = await q.OrderBy(a => a.Nom).AsNoTracking().ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("Id;Nom;Prénom;Nationalité;Nb Livres");
            foreach (var a in auteurs)
                sb.AppendLine($"{a.Id};\"{a.Nom}\";\"{a.Prenom}\";\"{a.Nationalite}\";{a.Livres.Count}");

            var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            return File(bytes, "text/csv", $"auteurs_{DateTime.Today:yyyyMMdd}.csv");
        }

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Auteur auteur)
        {
            if (!ModelState.IsValid) return View(auteur);
            _context.Add(auteur);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Auteur ajouté avec succès.";
            return RedirectToAction(nameof(Liste));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var auteur = await _context.Auteurs.FindAsync(id);
            if (auteur == null) return NotFound();
            return View(auteur);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Auteur auteur)
        {
            if (id != auteur.Id) return NotFound();
            if (!ModelState.IsValid) return View(auteur);
            try
            {
                _context.Update(auteur);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Auteur modifié avec succès.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Auteurs.Any(a => a.Id == id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Liste));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var auteur = await _context.Auteurs.Include(a => a.Livres).FirstOrDefaultAsync(a => a.Id == id);
            if (auteur == null) return NotFound();
            return View(auteur);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var auteur = await _context.Auteurs.Include(a => a.Livres).FirstOrDefaultAsync(a => a.Id == id);
            if (auteur == null) return RedirectToAction(nameof(Liste));
            if (auteur.Livres.Any())
            {
                TempData["Error"] = $"Impossible de supprimer « {auteur.Prenom} {auteur.Nom} » : {auteur.Livres.Count} livre(s) lui sont associés. Supprimez d'abord ses livres.";
                return RedirectToAction(nameof(Delete), new { id });
            }
            _context.Auteurs.Remove(auteur);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Auteur supprimé avec succès.";
            return RedirectToAction(nameof(Liste));
        }

        public async Task<IActionResult> Livres(int? id, string? recherche)
        {
            if (id == null) return NotFound();
            ViewBag.Recherche = recherche;
            var auteur = await _context.Auteurs.Include(a => a.Livres).FirstOrDefaultAsync(a => a.Id == id);
            if (auteur == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(recherche))
                auteur.Livres = auteur.Livres
                    .Where(l =>
                        l.Titre.Contains(recherche, StringComparison.OrdinalIgnoreCase) ||
                        l.ISBN.Contains(recherche, StringComparison.OrdinalIgnoreCase) ||
                        (l.Description != null && l.Description.Contains(recherche, StringComparison.OrdinalIgnoreCase)))
                    .ToList();

            return View(auteur);
        }
    }
}
