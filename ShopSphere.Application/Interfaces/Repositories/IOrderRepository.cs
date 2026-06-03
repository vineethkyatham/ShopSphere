

using ShopSphere.Domain.Entities;

namespace ShopSphere.Application.Interfaces.Repositories
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order);
        Task<List<Order>> GetOrdersByUserIdAsync(int userId);
        Task<Order?> GetByIdAsync(int id);
        Task SaveChangesAsync();
    }
}
