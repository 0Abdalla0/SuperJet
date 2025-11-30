using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Superjet.Data;
using Superjet.Models;

namespace Superjet.Controllers
{
    public class PassengersController : Controller
    {
        private readonly ApplicationDbContext _db;
        public PassengersController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.Passengers.ToListAsync();
            return View(list);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Passenger p)
        {
            if (!ModelState.IsValid) return View(p);
            _db.Passengers.Add(p);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
