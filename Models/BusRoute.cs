using System.ComponentModel.DataAnnotations;

namespace Superjet.Models
{
    public class BusRoute
    {
        public int Id { get; set; }

        [Required]
        public string RouteCode { get; set; } = string.Empty;

        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public TimeSpan Departure { get; set; }
        public TimeSpan Arrival { get; set; }
        public decimal Fare { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
