

using ShopSphere.Domain.Entities;

namespace ShopSphere.Application.Interfaces.Repositories
{
    public interface ICartRepository
    {
        Task<Cart?> GetUserCartAsync(int userId);
        Task AddCartAsync(Cart cart);
        void RemoveCartItem(CartItem item);
        Task<Cart?> GetUserCartWithProductsAsync(int userId);
        void RemoveCartItems(IEnumerable<CartItem> items);
        Task SaveChangesAsync();
    }
}
