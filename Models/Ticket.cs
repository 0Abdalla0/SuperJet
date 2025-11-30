using System.ComponentModel.DataAnnotations;

namespace Superjet.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        public int BusRouteId { get; set; }
        public BusRoute? BusRoute { get; set; }

        public int BusId { get; set; }
        public Bus? Bus { get; set; }

        public int PassengerId { get; set; }
        public Passenger? Passenger { get; set; }

        public DateTime TravelDate { get; set; }

        public int SeatNumber { get; set; }

        public decimal Price { get; set; }
        public string Status { get; set; } = "Valid";
    }
}
