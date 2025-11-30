using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Superjet.Data;
using Superjet.Models;

namespace Superjet.Controllers
{
    public class BusRoutesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public BusRoutesController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.BusRoutes.ToListAsync();
            return View(list);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BusRoute route)
        {
            if (!ModelState.IsValid) return View(route);
            _db.BusRoutes.Add(route);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var route = await _db.BusRoutes.FindAsync(id);
            if (route == null) return NotFound();
            return View(route);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BusRoute route)
        {
            if (id != route.Id) return BadRequest();
            if (!ModelState.IsValid) return View(route);
            _db.Entry(route).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var route = await _db.BusRoutes.FindAsync(id);
            if (route == null) return NotFound();
            return View(route);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var route = await _db.BusRoutes.FindAsync(id);
            if (route == null) return NotFound();
            return View(route);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var route = await _db.BusRoutes.FindAsync(id);
            if (route == null) return NotFound();
            _db.BusRoutes.Remove(route);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
