using Gestion_Bibliotheque.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gestion_Bibliotheque.Controllers
{
    [Authorize(Roles = "Bibliothecaire")]
    public class NotationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NotationController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Ajouter(Notation notation)
        {
            if (ModelState.IsValid)
            {
                notation.DateNotation = DateTime.Now;
                _context.Notations.Add(notation);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Merci pour votre avis !";
            }
            else
            {
                TempData["Error"] = "Veuillez renseigner votre prénom et une note.";
            }
            return RedirectToAction("Details", "Livre", new { id = notation.LivreId });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Supprimer(int id, int livreId)
        {
            var notation = await _context.Notations.FindAsync(id);
            if (notation != null)
            {
                _context.Notations.Remove(notation);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Avis supprimé.";
            }
            return RedirectToAction("Details", "Livre", new { id = livreId });
        }
    }
}
