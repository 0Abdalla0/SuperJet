using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Superjet.Data;
using Superjet.Models;

namespace Superjet.Controllers
{
    public class TicketsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public TicketsController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.Tickets.Include(t => t.Bus).Include(t => t.BusRoute).Include(t => t.Passenger).ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Routes = await _db.BusRoutes.ToListAsync();
            ViewBag.Buses = await _db.Buses.ToListAsync();
            ViewBag.Passengers = await _db.Passengers.ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ticket t)
        {
            if (!ModelState.IsValid) { ViewBag.Routes = await _db.BusRoutes.ToListAsync(); ViewBag.Buses = await _db.Buses.ToListAsync(); ViewBag.Passengers = await _db.Passengers.ToListAsync(); return View(t); }

            // seat uniqueness check
            var exists = await _db.Tickets.AnyAsync(x => x.BusId == t.BusId && x.TravelDate.Date == t.TravelDate.Date && x.SeatNumber == t.SeatNumber);
            if (exists) { ModelState.AddModelError(string.Empty, "Seat already taken for that bus/date"); ViewBag.Routes = await _db.BusRoutes.ToListAsync(); ViewBag.Buses = await _db.Buses.ToListAsync(); ViewBag.Passengers = await _db.Passengers.ToListAsync(); return View(t); }

            _db.Tickets.Add(t);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
