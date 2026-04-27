using BookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Controllers
{
    public class StatistikController : Controller
    {
        private readonly BookstoreDbContext _context;

        public StatistikController(BookstoreDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Statistik anzeigen
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Index()
        {
            //Top 5 meistbestellte Produkte
            //ncah ProduktId gruppieren, für jede Gruppe wird Bestellemenge berechnet
            //absteigend nach Menge sortieren
            var topProdukte = await _context.Bestelldetails
                .GroupBy(b => b.ProduktId)
                .Select(g => new
                {
                    ProduktId = g.Key,
                    GesamtMenge = g.Sum(x => x.Menge)
                })
                .OrderByDescending(x => x.GesamtMenge)
                .Take(5)
                .Join(_context.Produkts, b => b.ProduktId, p => p.Id,
                      (b, p) => new StatistikViewModel
                      {
                          ProduktName = p.Name,
                          Menge = b.GesamtMenge
                      })
                .ToListAsync();

            //5 am seltensten bestellte Produkte
            //nach ProduktId gruppieren und gesamte Bestellmenge pro Porudkt berechnen
            //aufsteigend sortieren
            var lowProdukte = await _context.Bestelldetails
                .GroupBy(b => b.ProduktId)
                .Select(g => new
                {
                    ProduktId = g.Key,
                    GesamtMenge = g.Sum(x => x.Menge)
                })
                .OrderBy(x => x.GesamtMenge)
                .Take(5)
                .Join(_context.Produkts,
                      b => b.ProduktId,
                      p => p.Id,
                      (b, p) => new StatistikViewModel
                      {
                          ProduktName = p.Name,
                          Menge = b.GesamtMenge
                      })
                .ToListAsync();

            //Bestellungen der letzten 4 Wochen
            //Bestelldatum innherhalb der letzten 28Tage
            //Kundendaten mit Include laden
            var letzteBestellungen = await _context.Bestellungs
                .Where(b => b.Bestelldatum >= DateTime.Now.AddDays(-28))
                .Include(b => b.Kunde)
                .ToListAsync();

            ViewBag.TopProdukte = topProdukte;
            ViewBag.LowProdukte = lowProdukte;
            ViewBag.LetzteBestellungen = letzteBestellungen;

            return View();
        }
    }
}