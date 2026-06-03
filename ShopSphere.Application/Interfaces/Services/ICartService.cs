
using ShopSphere.Application.DTOs.Cart;

namespace ShopSphere.Application.Interfaces.Services
{
    public interface ICartService
    {
        Task AddToCartAsync( int userId, AddToCartDto dto);

        Task<CartDto> GetCartAsync(int userId);
        Task UpdateCartItemAsync( int userId, int productId, int quantity);
        Task RemoveCartItemAsync(int userId,int productId);
        Task CheckoutAsync(int userId);

    }
}
