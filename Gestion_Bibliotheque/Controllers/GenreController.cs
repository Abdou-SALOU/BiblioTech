using Gestion_Bibliotheque.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_Bibliotheque.Controllers
{
    [Authorize(Roles = "Bibliothecaire")]
    public class GenreController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GenreController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Liste()
        {
            var genres = await _context.Genres
                .Include(g => g.Livres)
                .OrderBy(g => g.Nom)
                .ToListAsync();
            return View(genres);
        }

        public IActionResult Create() => View(new Genre { Couleur = "#6366f1", Icone = "bi-bookmark" });

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Genre genre)
        {
            if (!ModelState.IsValid) return View(genre);
            _context.Add(genre);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Genre « {genre.Nom} » créé avec succès.";
            return RedirectToAction(nameof(Liste));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var genre = await _context.Genres.FindAsync(id);
            if (genre == null) return NotFound();
            return View(genre);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Genre genre)
        {
            if (id != genre.Id) return NotFound();
            if (!ModelState.IsValid) return View(genre);
            try { _context.Update(genre); await _context.SaveChangesAsync(); TempData["Success"] = "Genre modifié."; }
            catch (DbUpdateConcurrencyException) { if (!_context.Genres.Any(g => g.Id == id)) return NotFound(); throw; }
            return RedirectToAction(nameof(Liste));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var genre = await _context.Genres.Include(g => g.Livres).FirstOrDefaultAsync(g => g.Id == id);
            if (genre == null) return NotFound();
            return View(genre);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var genre = await _context.Genres.FindAsync(id);
            if (genre != null) { _context.Genres.Remove(genre); await _context.SaveChangesAsync(); }
            TempData["Success"] = "Genre supprimé.";
            return RedirectToAction(nameof(Liste));
        }

        public async Task<IActionResult> Livres(int? id)
        {
            if (id == null) return NotFound();
            var genre = await _context.Genres
                .Include(g => g.Livres).ThenInclude(l => l.Auteur)
                .Include(g => g.Livres).ThenInclude(l => l.Emprunts)
                .Include(g => g.Livres).ThenInclude(l => l.Notations)
                .FirstOrDefaultAsync(g => g.Id == id);
            if (genre == null) return NotFound();
            return View(genre);
        }
    }
}
