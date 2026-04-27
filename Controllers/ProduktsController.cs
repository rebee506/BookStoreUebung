using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BookStore.Models;

namespace BookStore.Controllers
{
    public class ProduktsController : Controller
    {
        private readonly BookstoreDbContext _context;

        public ProduktsController(BookstoreDbContext context)
        {
            _context = context;
        }

        // GET: Produkts
        /// <summary>
        /// zeigt alle Produkte in Liste an
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Index()
        {
            var bookstoreDbContext = _context.Produkts.Include(p => p.Typ);
            return View(await bookstoreDbContext.ToListAsync());
        }

        // GET: Produkts/Details/5
        /// <summary>
        /// zeigt die Detailansicht eines ausgewählten Produktes an
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var produkt = await _context.Produkts
                .Include(p => p.Typ)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (produkt == null)
            {
                return NotFound();
            }

            return View(produkt);
        }

        // GET: Produkts/Create
        /// <summary>
        /// Erstellen eines neuen produkts
        /// </summary>
        /// <returns></returns>
        public IActionResult Create()
        {
            ViewData["TypId"] = new SelectList(_context.ProduktTyps, "Id", "Name");
          //  ViewData["TypId"] = new SelectList(_context.ProduktTyps, "Id", "Id");
            return View();
        }

        // POST: Produkts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        /// <summary>
        /// zum Erstellen eines neuen Produkts
        /// </summary>
        /// <param name="produkt"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Preis,Beschreibung,ImgUrl,TypId")] Produkt produkt)
        {
            if (ModelState.IsValid)
            {
                _context.Add(produkt);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
          //  ViewData["TypId"] = new SelectList(_context.ProduktTyps, "Id", "Id", produkt.TypId);
            ViewData["TypId"] = new SelectList(_context.ProduktTyps, "Id", "Name", produkt.TypId);
            return View(produkt);
        }

        // GET: Produkts/Edit/5
        /// <summary>
        /// zum Bearbeiten eines Produkts
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var produkt = await _context.Produkts.FindAsync(id);
            if (produkt == null)
            {
                return NotFound();
            }
           // ViewData["TypId"] = new SelectList(_context.ProduktTyps, "Id", "Id", produkt.TypId);
            ViewData["TypId"] = new SelectList(_context.ProduktTyps, "Id", "Name", produkt.TypId);
            return View(produkt);
        }

        // POST: Produkts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        /// <summary>
        /// speichert Änderungen eines bearbeiteten Produkts
        /// </summary>
        /// <param name="id"></param>
        /// <param name="produkt"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("Id,Name,Preis,Beschreibung,ImgUrl,TypId")] Produkt produkt)
        {
            if (id != produkt.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(produkt);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProduktExists(produkt.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            // ViewData["TypId"] = new SelectList(_context.ProduktTyps, "Id", "Id", produkt.TypId);
            ViewData["TypId"] = new SelectList(_context.ProduktTyps, "Id", "Name", produkt.TypId);
            return View(produkt);
        }

        // GET: Produkts/Delete/5
        /// <summary>
        /// Löschbestätigung für Produkt
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var produkt = await _context.Produkts
                .Include(p => p.Typ)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (produkt == null)
            {
                return NotFound();
            }

            return View(produkt);
        }

        // POST: Produkts/Delete/5
        /// <summary>
        /// löscht Produkt
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var produkt = await _context.Produkts.FindAsync(id);
            if (produkt != null)
            {
                _context.Produkts.Remove(produkt);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// prüft, ob ein Produkt mit der eingegebenen Id existiert
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private bool ProduktExists(long id)
        {
            return _context.Produkts.Any(e => e.Id == id);
        }
    }
}
