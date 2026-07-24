using Gestion_Bibliotheque.Helpers;
using Gestion_Bibliotheque.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Gestion_Bibliotheque.Controllers
{
    public class AccountController : Controller
    {
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;

        public AccountController(IConfiguration config, ApplicationDbContext context)
        {
            _config  = config;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Login(string? returnUrl)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                // Cookie obsolète (ancien rôle "Admin") → déconnexion pour éviter la boucle
                if (!User.IsInRole("Bibliothecaire") && !User.IsInRole("Lecteur"))
                {
                    await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                    ViewBag.ReturnUrl = returnUrl;
                    return View();
                }
                return RedirectByRole();
            }
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password, string? returnUrl)
        {
            string? claimName    = null;
            string? claimRole    = null;
            string? claimCompteId = null;
            string? claimMembreId = null;

            // 1. Check config admin account
            var adminUser = _config["Bibliotheque:AdminUsername"] ?? "admin";
            var adminPass = _config["Bibliotheque:AdminPassword"] ?? "biblio2026";

            if (username == adminUser && password == adminPass)
            {
                claimName = username;
                claimRole = "Bibliothecaire";
            }
            else
            {
                // 2. Check DB lecteur accounts (by email)
                var compte = await _context.CompteUtilisateurs
                    .Include(c => c.Membre)
                    .FirstOrDefaultAsync(c => c.Email == username);

                if (compte != null && PasswordHelper.Verify(password, compte.MotDePasseHash))
                {
                    claimName     = compte.Email;
                    claimRole     = compte.Role;
                    claimCompteId = compte.Id.ToString();
                    claimMembreId = compte.MembreId?.ToString() ?? "";
                }
            }

            if (claimName == null)
            {
                ModelState.AddModelError("", "Identifiants incorrects.");
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, claimName),
                new(ClaimTypes.Role, claimRole!),
            };
            if (claimCompteId != null) claims.Add(new Claim("CompteId",  claimCompteId));
            if (claimMembreId != null) claims.Add(new Claim("MembreId",  claimMembreId));

            var identity  = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
                new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8) });

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return claimRole == "Lecteur"
                ? RedirectToAction("Index", "Portail")
                : RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectByRole();
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            string prenom, string nom, string email,
            string telephone, string password, string passwordConfirm)
        {
            if (string.IsNullOrWhiteSpace(prenom) || string.IsNullOrWhiteSpace(nom) ||
                string.IsNullOrWhiteSpace(email)  || string.IsNullOrWhiteSpace(telephone) ||
                string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Tous les champs sont obligatoires.");
                return View();
            }

            if (password != passwordConfirm)
            {
                ModelState.AddModelError("", "Les mots de passe ne correspondent pas.");
                return View();
            }

            if (password.Length < 6)
            {
                ModelState.AddModelError("", "Le mot de passe doit contenir au moins 6 caractères.");
                return View();
            }

            var adminUser = _config["Bibliotheque:AdminUsername"] ?? "admin";
            if (email == adminUser || await _context.CompteUtilisateurs.AnyAsync(c => c.Email == email))
            {
                ModelState.AddModelError("", "Cet email est déjà utilisé.");
                return View();
            }

            // Créer le Membre lié
            var membre = new Membre
            {
                Prenom    = prenom,
                Nom       = nom,
                Email     = email,
                Telephone = telephone,
            };
            _context.Membres.Add(membre);
            await _context.SaveChangesAsync();

            // Créer le compte
            var compte = new CompteUtilisateur
            {
                Prenom         = prenom,
                Nom            = nom,
                Email          = email,
                MotDePasseHash = PasswordHelper.Hash(password),
                Role           = "Lecteur",
                MembreId       = membre.Id,
            };
            _context.CompteUtilisateurs.Add(compte);
            await _context.SaveChangesAsync();

            // Auto-connexion
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name,  email),
                new(ClaimTypes.Role,  "Lecteur"),
                new("CompteId",  compte.Id.ToString()),
                new("MembreId",  membre.Id.ToString()),
            };
            var identity  = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
                new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8) });

            TempData["Success"] = $"Bienvenue, {prenom} ! Votre compte lecteur a été créé avec succès.";
            return RedirectToAction("Index", "Portail");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        private IActionResult RedirectByRole() =>
            User.IsInRole("Lecteur")
                ? RedirectToAction("Index", "Portail")
                : RedirectToAction("Index", "Home");
    }
}
