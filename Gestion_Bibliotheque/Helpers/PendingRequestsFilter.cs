using Gestion_Bibliotheque.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace Gestion_Bibliotheque.Helpers
{
    public class PendingRequestsFilter : IAsyncActionFilter
    {
        private readonly ApplicationDbContext _context;

        public PendingRequestsFilter(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Injecter le badge uniquement pour le bibliothécaire
            if (context.Controller is Controller ctrl && context.HttpContext.User.IsInRole("Bibliothecaire"))
            {
                ctrl.ViewBag.NbDemandesEnAttente = await _context.Emprunts
                    .CountAsync(e => e.Statut == "EnAttente");
            }

            await next();
        }
    }
}
