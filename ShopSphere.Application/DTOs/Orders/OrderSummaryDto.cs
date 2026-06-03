

namespace ShopSphere.Application.DTOs.Orders
{
    public class OrderSummaryDto
    {
        public int OrderId { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}

