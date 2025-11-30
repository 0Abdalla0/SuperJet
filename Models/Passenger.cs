using System.ComponentModel.DataAnnotations;

namespace Superjet.Models
{
    public class Passenger
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
