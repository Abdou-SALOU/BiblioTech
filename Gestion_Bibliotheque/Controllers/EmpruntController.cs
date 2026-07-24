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
    public class EmpruntController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 10;

        public EmpruntController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? statut, string? recherche, int page = 1)
        {
            ViewBag.Statut    = statut;
            ViewBag.Recherche = recherche;
            ViewBag.PaginationAction     = nameof(Index);
            ViewBag.PaginationRouteExtra = new Dictionary<string, string?> { ["statut"] = statut, ["recherche"] = recherche };

            // Base : exclure les demandes en attente et refusées de la vue circulation normale
            IQueryable<Emprunt> q = _context.Emprunts.Where(e => e.Statut == "Approuve");

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                var pattern = $"%{recherche}%";
                q = q.Where(e =>
                    (e.Membre != null && (EF.Functions.Like(e.Membre.Nom, pattern) || EF.Functions.Like(e.Membre.Prenom, pattern))) ||
                    (e.Livre  != null && EF.Functions.Like(e.Livre.Titre, pattern)));
            }

            // Totaux globaux (avant filtre statut)
            var seuilRetard = DateTime.Today.AddDays(-BiblioConfig.DureeEmpruntJours);
            ViewBag.TotalEnCours    = await q.CountAsync(e => e.DateRetour == null);
            ViewBag.TotalRendus     = await q.CountAsync(e => e.DateRetour != null);
            ViewBag.TotalEnRetard   = await q.CountAsync(e => e.DateRetour == null && e.DateEmprunt < seuilRetard);
            ViewBag.TotalEnAttente  = await _context.Emprunts.CountAsync(e => e.Statut == "EnAttente");

            q = statut switch
            {
                "en_cours"   => q.Where(e => e.DateRetour == null),
                "rendu"      => q.Where(e => e.DateRetour != null),
                "retard"     => q.Where(e => e.DateRetour == null && e.DateEmprunt < seuilRetard),
                "en_attente" => _context.Emprunts.Where(e => e.Statut == "EnAttente"),
                _            => q
            };

            var totalCount = await q.CountAsync();
            var items = await q
                .OrderByDescending(e => e.DateEmprunt)
                .Skip((page - 1) * PageSize).Take(PageSize)
                .Include(e => e.Membre)
                .Include(e => e.Livre).ThenInclude(l => l!.Auteur)
                .AsSplitQuery()
                .AsNoTracking()
                .ToListAsync();

            var paged = new PaginatedList<Emprunt>(items, totalCount, page, PageSize);
            return View(paged);
        }

        public async Task<IActionResult> Create()
        {
            var membres = await _context.Membres.OrderBy(m => m.Nom).ToListAsync();
            ViewData["MembreId"] = new SelectList(
                membres.Select(m => new { m.Id, Nom = m.Prenom + " " + m.Nom }), "Id", "Nom");

            var livresDisponibles = await _context.Livres
                .Include(l => l.Auteur)
                .Include(l => l.Emprunts)
                .Where(l => !l.Emprunts.Any(e => e.Statut == "Approuve" && e.DateRetour == null))
                .OrderBy(l => l.Titre)
                .ToListAsync();

            ViewData["LivreId"] = new SelectList(
                livresDisponibles.Select(l => new { l.Id, Titre = l.Titre + " — " + l.Auteur!.Prenom + " " + l.Auteur.Nom }),
                "Id", "Titre");

            ViewBag.AucunLivreDisponible = !livresDisponibles.Any();
            return View(new Emprunt { DateEmprunt = DateTime.Today });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Emprunt emprunt)
        {
            if (emprunt.DateRetour.HasValue && emprunt.DateRetour.Value == default)
                emprunt.DateRetour = null;

            var dejaEmprunte = await _context.Emprunts.AnyAsync(e => e.LivreId == emprunt.LivreId && e.Statut == "Approuve" && e.DateRetour == null);
            if (dejaEmprunte) ModelState.AddModelError("LivreId", "Ce livre est déjà emprunté.");

            var nbEmpruntsActifs = await _context.Emprunts.CountAsync(e => e.MembreId == emprunt.MembreId && e.Statut == "Approuve" && e.DateRetour == null);
            if (nbEmpruntsActifs >= BiblioConfig.MaxEmpruntsParMembre)
                ModelState.AddModelError("MembreId", $"Ce membre a déjà {BiblioConfig.MaxEmpruntsParMembre} emprunts en cours (limite atteinte).");

            if (!ModelState.IsValid) { await RechargerDropdowns(emprunt.MembreId, emprunt.LivreId); return View(emprunt); }

            emprunt.Statut       = "Approuve";
            emprunt.DateEcheance ??= emprunt.DateEmprunt.AddDays(BiblioConfig.DureeEmpruntJours);
            _context.Add(emprunt);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Emprunt enregistré avec succès.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Approuver(int id)
        {
            var emprunt = await _context.Emprunts.Include(e => e.Livre).FirstOrDefaultAsync(e => e.Id == id);
            if (emprunt == null || emprunt.Statut != "EnAttente") return NotFound();

            // Vérifier que le livre est encore disponible
            var dejaEmprunte = await _context.Emprunts.AnyAsync(e => e.LivreId == emprunt.LivreId && e.Statut == "Approuve" && e.DateRetour == null);
            if (dejaEmprunte)
            {
                TempData["Error"] = $"Impossible d'approuver : « {emprunt.Livre?.Titre} » est déjà emprunté.";
                return RedirectToAction(nameof(Index), new { statut = "en_attente" });
            }

            emprunt.Statut      = "Approuve";
            emprunt.DateEmprunt = DateTime.Today;
            // Conserver la date choisie par le membre si elle est encore dans le futur
            if (!emprunt.DateEcheance.HasValue || emprunt.DateEcheance.Value.Date <= DateTime.Today)
                emprunt.DateEcheance = DateTime.Today.AddDays(BiblioConfig.DureeEmpruntJours);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Demande approuvée — « {emprunt.Livre?.Titre} » est maintenant en circulation.";
            return RedirectToAction(nameof(Index), new { statut = "en_attente" });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Refuser(int id)
        {
            var emprunt = await _context.Emprunts.Include(e => e.Livre).FirstOrDefaultAsync(e => e.Id == id);
            if (emprunt == null || emprunt.Statut != "EnAttente") return NotFound();

            emprunt.Statut = "Refuse";
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Demande refusée pour « {emprunt.Livre?.Titre} ».";
            return RedirectToAction(nameof(Index), new { statut = "en_attente" });
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var emprunt = await _context.Emprunts.FindAsync(id);
            if (emprunt == null) return NotFound();

            var membres = await _context.Membres.OrderBy(m => m.Nom).ToListAsync();
            ViewData["MembreId"] = new SelectList(membres.Select(m => new { m.Id, Nom = m.Prenom + " " + m.Nom }), "Id", "Nom", emprunt.MembreId);

            var livres = await _context.Livres.Include(l => l.Auteur).Include(l => l.Emprunts).OrderBy(l => l.Titre).ToListAsync();
            var livresFiltres = livres.Where(l => !l.Emprunts.Any(e => e.Statut == "Approuve" && e.DateRetour == null) || l.Id == emprunt.LivreId)
                .Select(l => new { l.Id, Titre = l.Titre + " — " + l.Auteur!.Prenom + " " + l.Auteur.Nom + (l.EstDisponible ? "" : " [emprunté]") });
            ViewData["LivreId"] = new SelectList(livresFiltres, "Id", "Titre", emprunt.LivreId);
            return View(emprunt);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Emprunt emprunt)
        {
            if (id != emprunt.Id) return NotFound();
            if (emprunt.DateRetour.HasValue && emprunt.DateRetour.Value == default)
                emprunt.DateRetour = null;
            if (!ModelState.IsValid) { await RechargerDropdowns(emprunt.MembreId, emprunt.LivreId); return View(emprunt); }
            try { _context.Update(emprunt); await _context.SaveChangesAsync(); TempData["Success"] = "Emprunt modifié avec succès."; }
            catch (DbUpdateConcurrencyException) { if (!_context.Emprunts.Any(e => e.Id == id)) return NotFound(); throw; }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var emprunt = await _context.Emprunts.Include(e => e.Membre).Include(e => e.Livre).FirstOrDefaultAsync(e => e.Id == id);
            if (emprunt == null) return NotFound();
            return View(emprunt);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var emprunt = await _context.Emprunts.FindAsync(id);
            if (emprunt != null) { _context.Emprunts.Remove(emprunt); await _context.SaveChangesAsync(); }
            TempData["Success"] = "Emprunt supprimé avec succès.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> EmpruntsParMembre(int? id)
        {
            if (id == null) return NotFound();
            var membre = await _context.Membres
                .Include(m => m.Emprunts).ThenInclude(e => e.Livre).ThenInclude(l => l!.Auteur)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (membre == null) return NotFound();
            return View(membre);
        }

        [HttpPost]
        public async Task<IActionResult> Retourner(int id, string? retour)
        {
            var emprunt = await _context.Emprunts.FindAsync(id);
            if (emprunt != null && !emprunt.DateRetour.HasValue)
            {
                emprunt.DateRetour = DateTime.Today;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Retour enregistré — le livre est à nouveau disponible.";
            }
            return retour == "membre"
                ? RedirectToAction(nameof(EmpruntsParMembre), new { id = emprunt?.MembreId })
                : RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> ExportCsv(string? statut, string? recherche)
        {
            IQueryable<Emprunt> q = _context.Emprunts;

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                var pattern = $"%{recherche}%";
                q = q.Where(e =>
                    (e.Membre != null && (EF.Functions.Like(e.Membre.Nom, pattern) || EF.Functions.Like(e.Membre.Prenom, pattern))) ||
                    (e.Livre  != null && EF.Functions.Like(e.Livre.Titre, pattern)));
            }

            var seuilRetard = DateTime.Today.AddDays(-BiblioConfig.DureeEmpruntJours);
            q = statut switch
            {
                "en_cours" => q.Where(e => e.DateRetour == null),
                "rendu"    => q.Where(e => e.DateRetour != null),
                "retard"   => q.Where(e => e.DateRetour == null && e.DateEmprunt < seuilRetard),
                _          => q
            };

            var all = await q
                .Include(e => e.Membre)
                .Include(e => e.Livre).ThenInclude(l => l!.Auteur)
                .OrderByDescending(e => e.DateEmprunt)
                .AsSplitQuery()
                .AsNoTracking()
                .ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("Id;Membre;Livre;Auteur;Date Emprunt;Date Retour;Statut;Jours");
            foreach (var e in all)
            {
                var jours = e.EstRendu
                    ? (int)(e.DateRetour!.Value - e.DateEmprunt).TotalDays
                    : (int)(DateTime.Today - e.DateEmprunt).TotalDays;
                sb.AppendLine($"{e.Id};\"{e.Membre?.Prenom} {e.Membre?.Nom}\";\"{e.Livre?.Titre}\";\"{e.Livre?.Auteur?.Prenom} {e.Livre?.Auteur?.Nom}\";{e.DateEmprunt:dd/MM/yyyy};{(e.DateRetour.HasValue ? e.DateRetour.Value.ToString("dd/MM/yyyy") : "")};{(e.EstRendu ? "Rendu" : "En cours")};{jours}");
            }

            var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            return File(bytes, "text/csv", $"emprunts_{DateTime.Today:yyyyMMdd}.csv");
        }

        private async Task RechargerDropdowns(int membreId, int livreId)
        {
            var membres = await _context.Membres.OrderBy(m => m.Nom).ToListAsync();
            ViewData["MembreId"] = new SelectList(membres.Select(m => new { m.Id, Nom = m.Prenom + " " + m.Nom }), "Id", "Nom", membreId);

            var livres = await _context.Livres.Include(l => l.Auteur).Include(l => l.Emprunts)
                .Where(l => !l.Emprunts.Any(e => e.Statut == "Approuve" && e.DateRetour == null) || l.Id == livreId).OrderBy(l => l.Titre).ToListAsync();
            ViewData["LivreId"] = new SelectList(
                livres.Select(l => new { l.Id, Titre = l.Titre + " — " + l.Auteur!.Prenom + " " + l.Auteur.Nom }), "Id", "Titre", livreId);
        }
    }
}
