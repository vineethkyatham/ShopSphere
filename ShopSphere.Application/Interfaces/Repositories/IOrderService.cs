

using ShopSphere.Application.DTOs.Orders;

namespace ShopSphere.Application.Interfaces.Repositories
{
    public interface IOrderService
    {
        Task CreateOrderAsync(
            int userId, CreateOrderDto dto);

        Task<List<OrderSummaryDto>> GetMyOrdersAsync(int userId);
        Task UpdateOrderStatusAsync(int orderId, string status);
    }
}
