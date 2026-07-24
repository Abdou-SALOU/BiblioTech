using Gestion_Bibliotheque.Helpers;
using Gestion_Bibliotheque.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace Gestion_Bibliotheque.Controllers
{
    [Authorize(Roles = "Bibliothecaire")]
    public class LivreController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 10;

        public LivreController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Liste(string? filtre, string? recherche, int? genreId, string? vue, string? sortBy, string? sortDir, int page = 1)
        {
            vue = vue == "liste" ? "liste" : "grille";
            ViewBag.Filtre    = filtre;
            ViewBag.Recherche = recherche;
            ViewBag.GenreId   = genreId;
            ViewBag.Vue       = vue;
            ViewBag.SortBy    = sortBy  ?? "titre";
            ViewBag.SortDir   = sortDir ?? "asc";
            ViewBag.PaginationAction     = nameof(Liste);
            ViewBag.PaginationRouteExtra = new Dictionary<string, string?>
            {
                ["filtre"] = filtre, ["recherche"] = recherche,
                ["genreId"] = genreId?.ToString(), ["vue"] = vue,
                ["sortBy"] = sortBy, ["sortDir"] = sortDir
            };

            ViewBag.TousGenres = await _context.Genres.Include(g => g.Livres).OrderBy(g => g.Nom).ToListAsync();

            // Base IQueryable — filtres appliqués côté SQL
            IQueryable<Livre> q = _context.Livres;

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                var pattern = $"%{recherche}%";
                q = q.Where(l =>
                    EF.Functions.Like(l.Titre, pattern) ||
                    (l.Auteur != null && (
                        EF.Functions.Like(l.Auteur.Nom, pattern) ||
                        EF.Functions.Like(l.Auteur.Prenom, pattern))) ||
                    EF.Functions.Like(l.ISBN, pattern) ||
                    l.Genres.Any(g => EF.Functions.Like(g.Nom, pattern)) ||
                    (l.Description != null && EF.Functions.Like(l.Description, pattern)));
            }

            if (genreId.HasValue)
                q = q.Where(l => l.Genres.Any(g => g.Id == genreId));

            // Compteurs disponible/emprunté avant filtre statut — exprimés en SQL
            ViewBag.TotalDisponibles = await q.CountAsync(l => !l.Emprunts.Any(e => e.DateRetour == null));
            ViewBag.TotalEmpruntes   = await q.CountAsync(l =>  l.Emprunts.Any(e => e.DateRetour == null));

            q = filtre switch
            {
                "disponible" => q.Where(l => !l.Emprunts.Any(e => e.DateRetour == null)),
                "emprunte"   => q.Where(l =>  l.Emprunts.Any(e => e.DateRetour == null)),
                _            => q
            };

            q = (sortBy, sortDir) switch
            {
                ("auteur", "desc") => q.OrderByDescending(l => l.Auteur!.Nom),
                ("auteur", _)      => q.OrderBy(l => l.Auteur!.Nom),
                ("annee",  "desc") => q.OrderByDescending(l => l.AnneePublication),
                ("annee",  _)      => q.OrderBy(l => l.AnneePublication),
                ("titre",  "desc") => q.OrderByDescending(l => l.Titre),
                _                  => q.OrderBy(l => l.Titre),
            };

            var totalCount = await q.CountAsync();
            var items = await q
                .Skip((page - 1) * PageSize).Take(PageSize)
                .Include(l => l.Auteur)
                .Include(l => l.Emprunts).ThenInclude(e => e.Membre)
                .Include(l => l.Notations)
                .Include(l => l.Genres)
                .AsSplitQuery()
                .AsNoTracking()
                .ToListAsync();

            var paged = new PaginatedList<Livre>(items, totalCount, page, PageSize);
            return View(paged);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var livre = await _context.Livres
                .Include(l => l.Auteur)
                .Include(l => l.Emprunts).ThenInclude(e => e.Membre)
                .Include(l => l.Notations)
                .Include(l => l.Genres)
                .AsSplitQuery()
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == id);
            if (livre == null) return NotFound();
            return View(livre);
        }

        public async Task<IActionResult> Create()
        {
            await ChargerViewBag();
            return View(new Livre { AnneePublication = DateTime.Now.Year });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Livre livre, int[] genreIds)
        {
            if (!ModelState.IsValid) { await ChargerViewBag(genreIds); return View(livre); }

            if (genreIds.Any())
                livre.Genres = await _context.Genres.Where(g => genreIds.Contains(g.Id)).ToListAsync();

            _context.Add(livre);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Livre ajouté avec succès.";
            return RedirectToAction(nameof(Liste));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var livre = await _context.Livres.Include(l => l.Genres).FirstOrDefaultAsync(l => l.Id == id);
            if (livre == null) return NotFound();
            await ChargerViewBag(livre.Genres.Select(g => g.Id).ToArray());
            return View(livre);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Livre livre, int[] genreIds)
        {
            if (id != livre.Id) return NotFound();
            if (!ModelState.IsValid) { await ChargerViewBag(genreIds); return View(livre); }

            var existing = await _context.Livres.Include(l => l.Genres).FirstOrDefaultAsync(l => l.Id == id);
            if (existing == null) return NotFound();

            existing.Titre            = livre.Titre;
            existing.ISBN             = livre.ISBN;
            existing.AnneePublication = livre.AnneePublication;
            existing.AuteurId         = livre.AuteurId;
            existing.Description      = livre.Description;
            existing.Genres           = await _context.Genres.Where(g => genreIds.Contains(g.Id)).ToListAsync();

            try { await _context.SaveChangesAsync(); TempData["Success"] = "Livre modifié avec succès."; }
            catch (DbUpdateConcurrencyException) { if (!_context.Livres.Any(l => l.Id == id)) return NotFound(); throw; }
            return RedirectToAction(nameof(Liste));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var livre = await _context.Livres
                .Include(l => l.Auteur).Include(l => l.Emprunts).Include(l => l.Genres)
                .FirstOrDefaultAsync(l => l.Id == id);
            if (livre == null) return NotFound();
            return View(livre);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var livre = await _context.Livres.FindAsync(id);
            if (livre != null) { _context.Livres.Remove(livre); await _context.SaveChangesAsync(); }
            TempData["Success"] = "Livre supprimé.";
            return RedirectToAction(nameof(Liste));
        }

        public async Task<IActionResult> ExportCsv(string? filtre, string? recherche, int? genreId)
        {
            IQueryable<Livre> q = _context.Livres;

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                var pattern = $"%{recherche}%";
                q = q.Where(l => EF.Functions.Like(l.Titre, pattern) ||
                                 (l.Auteur != null && EF.Functions.Like(l.Auteur.Nom, pattern)));
            }
            if (genreId.HasValue) q = q.Where(l => l.Genres.Any(g => g.Id == genreId));
            q = filtre switch
            {
                "disponible" => q.Where(l => !l.Emprunts.Any(e => e.DateRetour == null)),
                "emprunte"   => q.Where(l =>  l.Emprunts.Any(e => e.DateRetour == null)),
                _            => q
            };

            var all = await q
                .Include(l => l.Auteur).Include(l => l.Emprunts).Include(l => l.Genres)
                .OrderBy(l => l.Titre)
                .AsSplitQuery()
                .AsNoTracking()
                .ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("Id;Titre;Auteur;ISBN;Année;Genres;Statut;Nb Emprunts");
            foreach (var l in all)
                sb.AppendLine($"{l.Id};\"{l.Titre}\";\"{l.Auteur?.Prenom} {l.Auteur?.Nom}\";{l.ISBN};{l.AnneePublication};\"{string.Join(", ", l.Genres.Select(g => g.Nom))}\";{(l.EstDisponible ? "Disponible" : "Emprunté")};{l.Emprunts.Count}");

            var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            return File(bytes, "text/csv", $"livres_{DateTime.Today:yyyyMMdd}.csv");
        }

        private async Task ChargerViewBag(int[]? selectedGenreIds = null)
        {
            ViewData["AuteurId"] = new SelectList(
                _context.Auteurs.OrderBy(a => a.Nom).Select(a => new { a.Id, NomComplet = a.Prenom + " " + a.Nom }),
                "Id", "NomComplet");
            var genres = await _context.Genres.OrderBy(g => g.Nom).ToListAsync();
            ViewBag.TousGenres       = genres;
            ViewBag.GenresSelectionnes = selectedGenreIds ?? Array.Empty<int>();
        }
    }
}
