using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeManagement.Models
{
    public class Inventory
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string ItemName { get; set; } = string.Empty;

        [StringLength(100)]
        public string Category { get; set; } = string.Empty; // Ingredient, Supply, Equipment

        public int Quantity { get; set; } = 0;

        [StringLength(50)]
        public string Unit { get; set; } = "Unit"; // kg, liter, piece, etc.

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalValue { get; set; } = 0;

        public int MinimumStock { get; set; } = 10; // Alert when below this

        [StringLength(200)]
        public string Supplier { get; set; } = string.Empty;

        public DateTime LastRestocked { get; set; } = DateTime.Now;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [StringLength(500)]
        public string Notes { get; set; } = string.Empty;
    }
}



