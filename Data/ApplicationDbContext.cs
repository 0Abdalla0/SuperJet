using Microsoft.EntityFrameworkCore;
using Superjet.Models;

namespace Superjet.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<BusRoute> BusRoutes { get; set; } = null!;
        public DbSet<Bus> Buses { get; set; } = null!;
        public DbSet<Passenger> Passengers { get; set; } = null!;
        public DbSet<Ticket> Tickets { get; set; } = null!;
    }
}
