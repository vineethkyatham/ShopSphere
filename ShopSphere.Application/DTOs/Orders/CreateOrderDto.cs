

using System.Diagnostics.Contracts;

namespace ShopSphere.Application.DTOs.Orders
{
    public class CreateOrderDto
    {
        public List<CreateOrderItemDto> Items { get; set; }
                = new();
    }
}
