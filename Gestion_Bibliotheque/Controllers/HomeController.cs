using System.Diagnostics;
using System.Text.Json;
using Gestion_Bibliotheque.Helpers;
using Gestion_Bibliotheque.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_Bibliotheque.Controllers;

[Authorize(Roles = "Bibliothecaire")]
public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _config;

    public HomeController(ApplicationDbContext context, IConfiguration config)
    {
        _context = context;
        _config  = config;
    }

    public async Task<IActionResult> Index()
    {
        // ── Compteurs principaux ──────────────────────────────────────
        ViewBag.NbAuteurs          = await _context.Auteurs.CountAsync();
        ViewBag.NbLivres           = await _context.Livres.CountAsync();
        ViewBag.NbMembres          = await _context.Membres.CountAsync();
        ViewBag.NbEmprunts         = await _context.Emprunts.CountAsync();
        ViewBag.NbEmpruntsEnCours  = await _context.Emprunts.CountAsync(e => e.DateRetour == null);
        ViewBag.NbEmpruntsRendus   = await _context.Emprunts.CountAsync(e => e.DateRetour != null);
        ViewBag.NbEnRetard         = await _context.Emprunts.CountAsync(e => e.DateRetour == null
                                         && e.DateEmprunt < DateTime.Today.AddDays(-BiblioConfig.DureeEmpruntJours));

        // ── Livres disponibles vs empruntés (calcul SQL — pas de full load) ──
        ViewBag.NbDisponibles = await _context.Livres
            .CountAsync(l => !l.Emprunts.Any(e => e.DateRetour == null));
        ViewBag.NbEmpruntes   = await _context.Livres
            .CountAsync(l =>  l.Emprunts.Any(e => e.DateRetour == null));

        // ── Emprunts des 6 derniers mois (pour le graphique barres) ───
        var sixMoisAgo = DateTime.Today.AddMonths(-5);
        var debutMois  = new DateTime(sixMoisAgo.Year, sixMoisAgo.Month, 1);

        var empruntsParMois = await _context.Emprunts
            .Where(e => e.DateEmprunt >= debutMois)
            .ToListAsync();

        var moisLabels  = new List<string>();
        var moisCounts  = new List<int>();
        var retourCounts = new List<int>();

        for (int i = 5; i >= 0; i--)
        {
            var mois = DateTime.Today.AddMonths(-i);
            moisLabels.Add(mois.ToString("MMM yyyy", new System.Globalization.CultureInfo("fr-FR")));
            moisCounts.Add(empruntsParMois.Count(e => e.DateEmprunt.Month == mois.Month && e.DateEmprunt.Year == mois.Year));
            retourCounts.Add(empruntsParMois.Count(e => e.DateRetour.HasValue && e.DateRetour.Value.Month == mois.Month && e.DateRetour.Value.Year == mois.Year));
        }

        ViewBag.ChartMoisLabels  = JsonSerializer.Serialize(moisLabels);
        ViewBag.ChartMoisEmprunts = JsonSerializer.Serialize(moisCounts);
        ViewBag.ChartMoisRetours  = JsonSerializer.Serialize(retourCounts);

        // ── Nom du bibliothécaire ─────────────────────────────────────
        ViewBag.NomBibliothecaire = _config["Bibliotheque:NomBibliothecaire"] ?? "Bibliothécaire";

        // ── Top 5 auteurs par nombre de livres (projection, pas d'Include lourd) ──
        var topAuteursProj = await _context.Auteurs
            .Select(a => new { a.Prenom, a.Nom, NbLivres = a.Livres.Count })
            .OrderByDescending(a => a.NbLivres)
            .Take(5)
            .ToListAsync();

        ViewBag.TopAuteursLabels = JsonSerializer.Serialize(topAuteursProj.Select(a => a.Prenom + " " + a.Nom).ToList());
        ViewBag.TopAuteursData   = JsonSerializer.Serialize(topAuteursProj.Select(a => a.NbLivres).ToList());

        // ── 5 derniers emprunts ───────────────────────────────────────
        var derniersEmprunts = await _context.Emprunts
            .Include(e => e.Membre)
            .Include(e => e.Livre)
            .OrderByDescending(e => e.DateEmprunt)
            .Take(5)
            .AsNoTracking()
            .ToListAsync();
        ViewBag.DerniersEmprunts = derniersEmprunts;

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
