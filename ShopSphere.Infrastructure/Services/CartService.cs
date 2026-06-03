
using Microsoft.EntityFrameworkCore;
using ShopSphere.Application.DTOs.Cart;
using ShopSphere.Application.Interfaces.Repositories;
using ShopSphere.Application.Interfaces.Services;
using ShopSphere.Domain.Entities;
using ShopSphere.Persistence.Contexts;

namespace ShopSphere.Infrastructure.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepo;
        private readonly IOrderRepository _orderRepo;
        private readonly ApplicationDbContext _context;

        public CartService(ICartRepository cartRepo, IOrderRepository orderRepo, ApplicationDbContext context)
        {
            _cartRepo = cartRepo;
            _orderRepo = orderRepo;
            _context = context;

        }

        public async Task AddToCartAsync(int userId, AddToCartDto dto)
        {
            var cart =
            await _cartRepo.GetUserCartAsync(userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId
                };

                await _cartRepo.AddCartAsync(cart);
            }

            var existingItem =
            cart.CartItems.FirstOrDefault(x =>
                x.ProductId == dto.ProductId);

            if (existingItem != null)
            {
                existingItem.Quantity += dto.Quantity;
            }
            else
            {
                cart.CartItems.Add(new CartItem
                {
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity
                });
            }
            await _cartRepo.SaveChangesAsync();
        }

        public async Task<CartDto> GetCartAsync(int userId)
        {
            var cart =
            await _cartRepo.GetUserCartAsync(userId);

            if (cart == null)
            {
                return new CartDto();
            }

            var result = new CartDto();

            foreach (var item in cart.CartItems)
            {
                result.Items.Add(new CartItemDto
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    Quantity = item.Quantity,
                    Price = item.Product.Price,
                    SubTotal =
                        item.Product.Price * item.Quantity
                });
            }
            result.TotalAmount =
                 result.Items.Sum(x => x.SubTotal);

            return result;
        }

        public async Task UpdateCartItemAsync( int userId,int productId,int quantity)
        {
            var cart =
                await _cartRepo.GetUserCartAsync(userId);

            if (cart == null)
            {
                throw new Exception("Cart not found");
            }

            var item = cart.CartItems
                .FirstOrDefault(x => x.ProductId == productId);

            if (item == null)
            {
                throw new Exception("Cart item not found");
            }

            item.Quantity = quantity;

            await _cartRepo.SaveChangesAsync();
        }

        public async Task RemoveCartItemAsync(int userId,int productId)
        {
            var cart =
                await _cartRepo.GetUserCartAsync(userId);

            if (cart == null)
            {
                throw new Exception("Cart not found");
            }

            var item = cart.CartItems
                .FirstOrDefault(x => x.ProductId == productId);

            if (item == null)
            {
                throw new Exception("Cart item not found");
            }

            _cartRepo.RemoveCartItem(item);

            await _cartRepo.SaveChangesAsync();
        }

        public async Task CheckoutAsync(int userId)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var cart =
                    await _cartRepo.GetUserCartWithProductsAsync(userId);

                if (cart == null || !cart.CartItems.Any())
                {
                    throw new Exception("Cart is empty");
                }

                decimal totalAmount = 0;

                var order = new Order
                {
                    UserId = userId,
                    Status = "Pending"
                };

                foreach (var item in cart.CartItems)
                {
                    if (item.Product.StockQuantity < item.Quantity)
                    {
                        throw new Exception(
                            $"Insufficient stock for {item.Product.Name}");
                    }

                    item.Product.StockQuantity -= item.Quantity;

                    totalAmount +=
                        item.Product.Price * item.Quantity;

                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.Product.Price
                    });
                }

                order.TotalAmount = totalAmount;

                await _orderRepo.AddAsync(order);

                _cartRepo.RemoveCartItems(cart.CartItems);

                await _orderRepo.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }

}
