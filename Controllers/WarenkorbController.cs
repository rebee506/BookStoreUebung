using BookStore.Extensions;
using BookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Controllers
{

    public class WarenkorbController : Controller
    {
        private readonly BookstoreDbContext _context;
        public WarenkorbController(BookstoreDbContext context)
        {
            _context = context;
        }

        //für Warenkorb Session
        private const string CartSessionKey = "Cart";

        /// <summary>
        /// zeigt den Inhalt des Warenkorbs an
        /// </summary>
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<Warenkorb>>(CartSessionKey) ?? new List<Warenkorb>();
            return View(cart);
        }

        /// <summary>
        /// Fügt ein Produkt zum Warenkorb hinzu
        /// bei exists wird menge erhöht
        /// </summary>
        /// <param name="produktId">ID des Produktes</param>
        /// <param name="name">Name des Produktes</param>
        /// <param name="preis">Preis des Produktes</param>
        /// <param name="imgUrl">Bildpfad</param>
        /// <returns>Weiterleitung zum Warenkorb</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Hinzufuegen(long produktId, string name, decimal preis, string? imgUrl)
        {
            //Warenkorb aus session holen
            var cart = HttpContext.Session.GetObjectFromJson<List<Warenkorb>>(CartSessionKey) ?? new List<Warenkorb>();

            //Menge erhöhen
            var existingItem = cart.FirstOrDefault(c => c.ProduktId == produktId);

            if (existingItem != null)
            {
                existingItem.Menge++;
            }
            else
            {//zu Warenkorb hinzufügen
                cart.Add(new Warenkorb
                {
                    ProduktId = produktId,
                    ProduktName = name,
                    Preis = preis,
                    ImgUrl = imgUrl,
                    Menge = 1
                });
            }

            //Warenkorb in Session speichern
            HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);

            //Warenkorbseite wechseln
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// entfernt ein Produkt aus dem Warenkorb
        /// </summary>
        /// <param name="produktId">ID des zu entfernenden Produktes</param>
        /// <returns>Weiterleitung zum Warenkorb</returns>
        public IActionResult Entfernen(long produktId)
        {
            //Warenkorb laden...
            var cart = HttpContext.Session.GetObjectFromJson<List<Warenkorb>>(CartSessionKey) ?? new List<Warenkorb>();

            //Item suchen...
            var item = cart.FirstOrDefault(c => c.ProduktId == produktId);
           
            if (item != null)
            {
                cart.Remove(item);
            }

            //Warenkorb wieder speichern
            HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// leert den Warenkorbs
        /// </summary>
        /// <returns>Weiterleitung zum Warenkorb</returns>
        public IActionResult Leeren()
        {
            HttpContext.Session.Remove(CartSessionKey);
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Zahlungsartn, Adresseneingabe...
        /// </summary>
        /// <returns></returns>
        public IActionResult Checkout()
        {
            return View();
        }

        /// <summary>
        /// erstellt Kunde, bestellung und details
        /// Rechnung weiterleitung...
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            //Warenkorb holen
            var cart = HttpContext.Session.GetObjectFromJson<List<Warenkorb>>("Cart");

            if (cart == null || !cart.Any())
            {
                return RedirectToAction("Index");
            }

            //püfen ob Kunde bereits existiert
            var kunde = await _context.Kundes.FirstOrDefaultAsync(k => k.Email == model.Email);

            if (kunde == null)
            {
                //Kunde erstellen
                kunde = new Kunde
                {
                    Benutzername = model.Email, //vereinfachte Prüfung
                    Email = model.Email,
                    Addresse = model.Rechnungsadresse,
                    Telefonnummer = model.Telefonnummer,
                    PasswordHash = "test", //Dummy für Prüfung weil kein echtes register
                    IstAdmin = false
                };

                _context.Kundes.Add(kunde);
                await _context.SaveChangesAsync();
            }

            //Bestellung erstellen
            var bestellung = new Bestellung
            {
                KundeId = kunde.Id,
                Lieferadresse = model.Lieferadresse,
                Gesamtsumme = cart.Sum(x => x.Gesamtpreis)  //Gesamtsumme der Produkte
            };

            _context.Bestellungs.Add(bestellung);
            await _context.SaveChangesAsync();

            //Bestelldetails speichern
            foreach (var item in cart)
            {
                var detail = new Bestelldetail
                {
                    BestellId = bestellung.Id,
                    ProduktId = item.ProduktId,
                    Menge = item.Menge,
                    Preis = item.Preis
                };

                _context.Bestelldetails.Add(detail);
            }

            await _context.SaveChangesAsync();

            //Warenkorb leeren
            HttpContext.Session.Remove("Cart");

            //Rechnung anzeigen...
            return RedirectToAction("Rechnung", new { id = bestellung.Id });
        }

        /// <summary>
        /// zeigt die Rechnung einer Bestellung an
        /// Kunde + Produkte
        /// </summary>
        /// <param name="id">ID der Bestellung</param>
        /// <returns>Rechnungsansicht</returns>
        public async Task<IActionResult> Rechnung(long id)
        {
            var bestellung = await _context.Bestellungs
                .Include(b => b.Kunde)
                .Include(b => b.Bestelldetails)
                    .ThenInclude(d => d.Produkt)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (bestellung == null)
            {
                return NotFound();
            }

            return View(bestellung);
        }
    }
}