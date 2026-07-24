using Gestion_Bibliotheque.Helpers;
using Gestion_Bibliotheque.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_Bibliotheque.Controllers
{
    [Authorize(Roles = "Lecteur")]
    public class PortailController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 12;

        public PortailController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int GetMembreId() =>
            int.TryParse(User.FindFirst("MembreId")?.Value, out var id) ? id : 0;

        public async Task<IActionResult> Index()
        {
            var membreId = GetMembreId();

            // Prénom du lecteur pour la salutation personnalisée
            var membre = await _context.Membres.AsNoTracking().FirstOrDefaultAsync(m => m.Id == membreId);
            ViewBag.PrenomLecteur = membre?.Prenom ?? "Lecteur";

            ViewBag.EmpruntsActifs = await _context.Emprunts
                .Include(e => e.Livre).ThenInclude(l => l!.Auteur)
                .Where(e => e.MembreId == membreId && e.Statut == "Approuve" && e.DateRetour == null)
                .OrderByDescending(e => e.DateEmprunt)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.DemandesEnAttente = await _context.Emprunts
                .Include(e => e.Livre).ThenInclude(l => l!.Auteur)
                .Where(e => e.MembreId == membreId && e.Statut == "EnAttente")
                .AsNoTracking()
                .ToListAsync();

            ViewBag.Historique = await _context.Emprunts
                .Include(e => e.Livre).ThenInclude(l => l!.Auteur)
                .Where(e => e.MembreId == membreId && e.DateRetour != null)
                .OrderByDescending(e => e.DateRetour)
                .Take(5)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.NbLivresDisponibles = await _context.Livres
                .CountAsync(l => !l.Emprunts.Any(e => e.Statut == "Approuve" && e.DateRetour == null));

            ViewBag.NbTotalLivres = await _context.Livres.CountAsync();

            // ─── Découverte du jour ─────────────────────────────────────
            // Pool : livres avec description, disponibles, non déjà connus du lecteur
            var dejaConnusIds = await _context.Emprunts
                .Where(e => e.MembreId == membreId)
                .Select(e => e.LivreId)
                .Distinct()
                .ToListAsync();

            var pool = await _context.Livres
                .Include(l => l.Auteur)
                .Include(l => l.Genres)
                .Include(l => l.Emprunts)
                .Where(l => l.Description != null && l.Description != "" && !dejaConnusIds.Contains(l.Id))
                .AsSplitQuery()
                .AsNoTracking()
                .ToListAsync();
            var disponibles = pool.Where(l => l.EstDisponible).ToList();

            if (disponibles.Any())
            {
                // Privilégier les genres préférés du lecteur si historique
                var genresPreferes = await _context.Emprunts
                    .Where(e => e.MembreId == membreId && e.Livre != null)
                    .SelectMany(e => e.Livre!.Genres)
                    .Select(g => g.Id)
                    .ToListAsync();
                var genresFavoris = genresPreferes.GroupBy(id => id)
                    .OrderByDescending(g => g.Count())
                    .Select(g => g.Key)
                    .ToHashSet();

                // Graine stable par jour et par lecteur
                var seed = (membreId * 7919) + DateTime.Today.DayOfYear + (DateTime.Today.Year * 1000);
                var rng  = new Random(seed);

                var avecGouts = disponibles
                    .Where(l => l.Genres.Any(g => genresFavoris.Contains(g.Id)))
                    .ToList();
                var bassin = avecGouts.Any() ? avecGouts : disponibles;
                ViewBag.LivreDecouverte = bassin[rng.Next(bassin.Count)];
            }

            return View();
        }

        public async Task<IActionResult> Catalogue(string? recherche, int page = 1)
        {
            ViewBag.Recherche = recherche ?? "";

            IQueryable<Livre> q = _context.Livres
                .Include(l => l.Auteur)
                .Include(l => l.Genres)
                .Include(l => l.Emprunts)
                .Include(l => l.Notations);

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                var pattern = $"%{recherche}%";
                q = q.Where(l =>
                    EF.Functions.Like(l.Titre, pattern) ||
                    (l.Auteur != null &&
                        (EF.Functions.Like(l.Auteur.Nom, pattern) || EF.Functions.Like(l.Auteur.Prenom, pattern))));
            }

            var totalCount = await q.CountAsync();
            var items = await q
                .OrderBy(l => l.Titre)
                .Skip((page - 1) * PageSize).Take(PageSize)
                .AsSplitQuery()
                .AsNoTracking()
                .ToListAsync();

            ViewBag.Page       = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / PageSize);
            ViewBag.TotalCount = totalCount;
            return View(items);
        }

        public async Task<IActionResult> Suggestions()
        {
            var membreId = GetMembreId();

            // Livres déjà connus du membre (à exclure) : empruntés ou en demande
            var dejaConnusIds = await _context.Emprunts
                .Where(e => e.MembreId == membreId)
                .Select(e => e.LivreId)
                .Distinct()
                .ToListAsync();

            // Profil de goûts : genres les plus fréquents dans l'historique
            var genresPreferes = await _context.Emprunts
                .Where(e => e.MembreId == membreId && e.Livre != null)
                .SelectMany(e => e.Livre!.Genres)
                .GroupBy(g => new { g.Id, g.Nom, g.Couleur })
                .Select(g => new { g.Key.Id, g.Key.Nom, g.Key.Couleur, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(3)
                .ToListAsync();
            var genreIdsPreferes = genresPreferes.Select(g => g.Id).ToHashSet();

            // Auteurs préférés (utilisés pour enrichir la recommandation)
            var auteurIdsPreferes = await _context.Emprunts
                .Where(e => e.MembreId == membreId && e.Livre != null)
                .Select(e => e.Livre!.AuteurId)
                .Distinct()
                .ToListAsync();

            // Pool de candidats : livres disponibles non encore connus du membre
            var candidats = await _context.Livres
                .Include(l => l.Auteur)
                .Include(l => l.Genres)
                .Include(l => l.Emprunts)
                .Include(l => l.Notations)
                .Where(l => !dejaConnusIds.Contains(l.Id))
                .AsSplitQuery()
                .AsNoTracking()
                .ToListAsync();
            var disponibles = candidats.Where(l => l.EstDisponible).ToList();

            // Graine quotidienne pour que les suggestions changent chaque jour mais restent stables sur une journée
            var seed = (membreId * 7919) + DateTime.Today.DayOfYear + (DateTime.Today.Year * 1000);
            var rng = new Random(seed);

            // 1. Coup de cœur du jour : score = note moyenne (sur 5) + bonus aléatoire ; biais vers les mieux notés
            Livre? coupDeCoeur = disponibles
                .OrderByDescending(l => (l.NoteMoyenne ?? 3.0) * 10 + rng.NextDouble())
                .FirstOrDefault();

            // 2. Recommandations selon les goûts : livres dans les genres ou auteurs préférés
            var recommandes = new List<Livre>();
            if (genreIdsPreferes.Any() || auteurIdsPreferes.Any())
            {
                recommandes = disponibles
                    .Where(l => l.Id != coupDeCoeur?.Id)
                    .Where(l =>
                        l.Genres.Any(g => genreIdsPreferes.Contains(g.Id)) ||
                        auteurIdsPreferes.Contains(l.AuteurId))
                    .Select(l => new
                    {
                        Livre = l,
                        Score = l.Genres.Count(g => genreIdsPreferes.Contains(g.Id)) * 2
                              + (auteurIdsPreferes.Contains(l.AuteurId) ? 1 : 0)
                              + (l.NoteMoyenne ?? 3.0) / 5.0
                              + rng.NextDouble() * 0.5
                    })
                    .OrderByDescending(x => x.Score)
                    .Take(6)
                    .Select(x => x.Livre)
                    .ToList();
            }

            // 3. Surprises : aléatoire pur parmi le reste
            var idsExclus = recommandes.Select(l => l.Id)
                .Concat(coupDeCoeur != null ? new[] { coupDeCoeur.Id } : Array.Empty<int>())
                .ToHashSet();
            var surprises = disponibles
                .Where(l => !idsExclus.Contains(l.Id))
                .OrderBy(_ => rng.Next())
                .Take(6)
                .ToList();

            ViewBag.CoupDeCoeur     = coupDeCoeur;
            ViewBag.Recommandes     = recommandes;
            ViewBag.Surprises       = surprises;
            ViewBag.GenresPreferes  = genresPreferes.Select(g => new { g.Nom, g.Couleur }).ToList();
            ViewBag.HasHistorique   = dejaConnusIds.Any();
            return View();
        }

        public async Task<IActionResult> MesDemandes()
        {
            var membreId = GetMembreId();
            var demandes = await _context.Emprunts
                .Include(e => e.Livre).ThenInclude(l => l!.Auteur)
                .Where(e => e.MembreId == membreId)
                .OrderByDescending(e => e.DateEmprunt)
                .AsNoTracking()
                .ToListAsync();
            return View(demandes);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DemanderPret(int livreId, DateTime? dateRetourSouhaitee)
        {
            var membreId = GetMembreId();
            if (membreId == 0)
            {
                TempData["Error"] = "Votre compte n'est pas lié à un profil membre. Contactez le bibliothécaire.";
                return RedirectToAction(nameof(Catalogue));
            }

            var livre = await _context.Livres
                .Include(l => l.Emprunts)
                .FirstOrDefaultAsync(l => l.Id == livreId);
            if (livre == null) return NotFound();

            if (!livre.EstDisponible)
            {
                TempData["Error"] = $"« {livre.Titre} » n'est plus disponible actuellement.";
                return RedirectToAction(nameof(Catalogue));
            }

            // Pas de double demande
            var dejaEnCours = await _context.Emprunts.AnyAsync(e =>
                e.MembreId == membreId && e.LivreId == livreId &&
                (e.Statut == "EnAttente" || (e.Statut == "Approuve" && e.DateRetour == null)));
            if (dejaEnCours)
            {
                TempData["Error"] = "Vous avez déjà une demande en cours pour ce livre.";
                return RedirectToAction(nameof(Catalogue));
            }

            // Limite d'emprunts simultanés
            var nbActifs    = await _context.Emprunts.CountAsync(e => e.MembreId == membreId && e.Statut == "Approuve"  && e.DateRetour == null);
            var nbEnAttente = await _context.Emprunts.CountAsync(e => e.MembreId == membreId && e.Statut == "EnAttente");
            if (nbActifs + nbEnAttente >= BiblioConfig.MaxEmpruntsParMembre)
            {
                TempData["Error"] = $"Vous avez atteint la limite de {BiblioConfig.MaxEmpruntsParMembre} emprunts/demandes simultanés.";
                return RedirectToAction(nameof(Catalogue));
            }

            var minDate = DateTime.Today.AddDays(1);
            var maxDate = DateTime.Today.AddDays(BiblioConfig.MaxDureeEmpruntJours);
            var dateEcheance = dateRetourSouhaitee.HasValue ? dateRetourSouhaitee.Value.Date : DateTime.Today.AddDays(BiblioConfig.DureeEmpruntJours);
            if (dateEcheance < minDate) dateEcheance = minDate;
            if (dateEcheance > maxDate) dateEcheance = maxDate;

            var emprunt = new Emprunt
            {
                MembreId     = membreId,
                LivreId      = livreId,
                DateEmprunt  = DateTime.Today,
                DateEcheance = dateEcheance,
                Statut       = "EnAttente",
            };
            _context.Emprunts.Add(emprunt);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Votre demande pour « {livre.Titre} » a été envoyée. Le bibliothécaire vous confirmera rapidement.";
            return RedirectToAction(nameof(MesDemandes));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AnnulerDemande(int id)
        {
            var membreId = GetMembreId();
            var emprunt  = await _context.Emprunts.FirstOrDefaultAsync(e => e.Id == id && e.MembreId == membreId && e.Statut == "EnAttente");
            if (emprunt != null)
            {
                _context.Emprunts.Remove(emprunt);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Demande annulée.";
            }
            return RedirectToAction(nameof(MesDemandes));
        }
    }
}
