using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using BookStore.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace BookStore.Controllers
{
    /// <summary>
    /// Controller für Register, Login und Logout
    /// </summary>
    public class AccountController : Controller
    {
        //DB Zugriff
        private readonly BookstoreDbContext _context;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        public AccountController(BookstoreDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// zeigt das Registrierungsformular an
        /// wird aufgerufen wenn Benutzer Account Register öffnet
        /// </summary>
        public IActionResult Register()
        {
            return View();
        }

        /// <summary>
        /// speichert einen neuen Benutzer in der Datenbank
        /// EIngabeprüfung von Email, Benutzername ob schon existiert
        /// hasht Passwort
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]  //schutz gegen Cyber anriffe (Cross Site Request Forgery)
        public async Task<IActionResult> Register(Register model)
        {
            //prüft auf Validierung aus model
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            //bool für Prüfung ob Email schon existiert
            bool emailExists = await _context.Kundes.AnyAsync(k => k.Email == model.Email);
            if (emailExists)
            {
                //Fehlermeldung für exist email
                ModelState.AddModelError("Email", "Diese E-Mail-Adresse ist bereits registriert.");
                return View(model);
            }

            //prüft ob user schon existiert
            bool benutzerExists = await _context.Kundes.AnyAsync(k => k.Benutzername == model.Benutzername);
            if (benutzerExists)
            {
                //Fehlermeldung für Benutzer
                ModelState.AddModelError("Benutzername", "Dieser Benutzername ist bereits vergeben.");
                return View(model);
            }

            //Passwort Hash erstellen
            var hasher = new PasswordHasher<Kunde>();

            //Kundenobjekt
            var kunde = new Kunde
            {
                Benutzername = model.Benutzername,
                Email = model.Email,
                Addresse = model.Addresse,
                Telefonnummer = model.Telefonnummer,
                IstAdmin = false
            };

            //Passwort wird gehasht und im Hasher gespeichert
            kunde.PasswordHash = hasher.HashPassword(kunde, model.Passwort);
            //Dbcontext Kunde hinzufügen
            _context.Kundes.Add(kunde);
            await _context.SaveChangesAsync();
            //nach register wechselt zur login seite
            return RedirectToAction(nameof(Login));
        }

        /// <summary>
        /// zeigt das Login an
        /// </summary>
        public IActionResult Login()
        {
            return View();
        }

        /// <summary>
        /// meldet einen Benutzer an
        /// sucht Kunde anhand Email und prüft passw, erstellt login cookie
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(Login model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            //sucht kunde nach eingegebener email
            var kunde = await _context.Kundes.FirstOrDefaultAsync(k => k.Email == model.Email);

            if (kunde == null)
            {
                //Fehlermeldung für nicht gefundenen Kunde
                ModelState.AddModelError(string.Empty, "E-Mail oder Passwort ist falsch.");
                return View(model);
            }

            //prüft Passwort
            var hasher = new PasswordHasher<Kunde>();
            var result = hasher.VerifyHashedPassword(kunde, kunde.PasswordHash, model.Passwort);

            if (result == PasswordVerificationResult.Failed)
            {
                //Fehlermeldung Passwort
                ModelState.AddModelError(string.Empty, "E-Mail oder Passwort ist falsch.");
                return View(model);
            }

            //Bentuzerinfos im cookie speichern
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, kunde.Id.ToString()), //BentuzerId
                new Claim(ClaimTypes.Name, kunde.Benutzername), //Benutzername
                new Claim(ClaimTypes.Email, kunde.Email)    //Email
            };

            //Admin
            if (kunde.IstAdmin)
            {
                claims.Add(new Claim(ClaimTypes.Role, "Admin"));
            }

            //Claim = Information
            //ClaimsIdentity = Identität
            //ClaimsPrincipal = eingeloggter Benutzer
            
            //Identität des Users, cookie authentifizierung
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            //angemeldeter User im system => erstellt aus Userinefos eine Identität und legt cookie authentification verwendung fest
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            //login cookie erstellen, damit user auf seite angemeldet bleibt
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);

            //nach login wechselt zur Produkt seite
            return RedirectToAction("Index", "Produkts");
        }

        /// <summary>
        /// meldet den Benutzer ab
        /// </summary>
        public async Task<IActionResult> Logout()
        {
            //Login cookie entfernen
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            
            //Login seite weiterleiten
            return RedirectToAction(nameof(Login));
        }
    }
}