using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Superjet.Data;
using Superjet.Models;

namespace Superjet.Controllers
{
    public class BusesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public BusesController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.Buses.Include(b => b.BusRoute).ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Routes = await _db.BusRoutes.ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Bus bus)
        {
            if (!ModelState.IsValid) { ViewBag.Routes = await _db.BusRoutes.ToListAsync(); return View(bus); }
            _db.Buses.Add(bus);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var bus = await _db.Buses.FindAsync(id);
            if (bus == null) return NotFound();
            ViewBag.Routes = await _db.BusRoutes.ToListAsync();
            return View(bus);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Bus bus)
        {
            if (id != bus.Id) return BadRequest();
            if (!ModelState.IsValid) { ViewBag.Routes = await _db.BusRoutes.ToListAsync(); return View(bus); }
            _db.Entry(bus).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var bus = await _db.Buses.Include(b => b.BusRoute).FirstOrDefaultAsync(b => b.Id == id);
            if (bus == null) return NotFound();
            return View(bus);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var bus = await _db.Buses.FindAsync(id);
            if (bus == null) return NotFound();
            return View(bus);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bus = await _db.Buses.FindAsync(id);
            if (bus == null) return NotFound();
            _db.Buses.Remove(bus);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
