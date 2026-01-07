using System.ComponentModel.DataAnnotations;

namespace CafeManagement.Models
{
    public class Table
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string TableNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Available"; // Available, Occupied, Reserved, Cleaning

        public int Capacity { get; set; } = 4;

        [StringLength(200)]
        public string Location { get; set; } = string.Empty; // Inside, Outside, VIP, etc.

        public DateTime? ReservedUntil { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}



