using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeManagement.Models
{
    public class Report
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string ReportType { get; set; } = string.Empty; // Daily, Weekly, Monthly, Sales, Inventory

        public DateTime ReportDate { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalRevenue { get; set; } = 0;

        public int TotalOrders { get; set; } = 0;

        public int TotalCustomers { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalCost { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Profit { get; set; } = 0;

        [StringLength(2000)]
        public string Details { get; set; } = string.Empty; // JSON or text details

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int? CreatedByUserId { get; set; }

        // Navigation properties
        public User? CreatedByUser { get; set; }
    }
}



