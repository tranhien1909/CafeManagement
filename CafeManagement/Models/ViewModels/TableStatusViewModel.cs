namespace CafeManagement.Models.ViewModels
{
    public class TableStatusViewModel
    {
        public int Id { get; set; }
        public string TableNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public string Location { get; set; } = string.Empty;

        // Đơn hàng đang phục vụ (nếu có)
        public int? ActiveOrderId { get; set; }
        public string? ActiveOrderNumber { get; set; }
        public decimal? ActiveOrderTotal { get; set; }
    }
}



