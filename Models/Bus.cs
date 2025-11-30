using System.ComponentModel.DataAnnotations;

namespace Superjet.Models
{
    public class Bus
    {
        public int Id { get; set; }

        [Required]
        public string LicensePlate { get; set; } = string.Empty;

        public string Model { get; set; } = string.Empty;
        public int Capacity { get; set; }

        // relationship to BusRoute
        public int? BusRouteId { get; set; }
        public BusRoute? BusRoute { get; set; }
    }
}
