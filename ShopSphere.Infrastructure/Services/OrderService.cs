
using ShopSphere.Application.DTOs.Orders;
using ShopSphere.Application.Interfaces.Repositories;
using ShopSphere.Domain.Entities;
using ShopSphere.Persistence.Contexts;

namespace ShopSphere.Infrastructure.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IProductRepository _productRepo;
        private readonly ApplicationDbContext _context;

        public OrderService(IOrderRepository orderRepo, IProductRepository productRepo, ApplicationDbContext context)
        {
            _orderRepo = orderRepo; 
            _productRepo = productRepo;
            _context = context;
        }

        
        public async Task CreateOrderAsync(int userId, CreateOrderDto dto)
        {
           // System.Diagnostics.Debug.WriteLine(
           // $"OrderService Context: {_context.GetHashCode()}");

            await using var transaction =
                await _context.Database.BeginTransactionAsync();
            try
            {


                decimal totalAmount = 0;

                var order = new Order
                {
                    UserId = userId
                };

                foreach (var item in dto.Items)
                {
                    var product =
                       await _productRepo.GetByIdAsync(item.ProductId);

                    if (product == null)
                    {
                        throw new Exception(
                            $"product  {item.ProductId} not found");
                    }
                    if (product.StockQuantity < item.Quantity)
                    {
                        throw new Exception(
                            $"Insufficient stock for {product.Name}");
                    }
                    product.StockQuantity -= item.Quantity;

                    totalAmount +=
                        product.Price * item.Quantity;

                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price
                    });
                }

                order.TotalAmount = totalAmount;

                await _orderRepo.AddAsync(order);
                await _orderRepo.SaveChangesAsync();

                //throw new Exception("Transaction test");
  
                await transaction.CommitAsync();

            }
            catch (Exception ex)
            {
                //Console.WriteLine("Rollback executed");
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<OrderSummaryDto>> GetMyOrdersAsync(int userId)
        {
            var orders =
                  await _orderRepo.GetOrdersByUserIdAsync(userId);

            return orders.Select(o => new OrderSummaryDto
            {
                OrderId = o.Id,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Status = o.Status
            }).ToList();
        }

        public async Task UpdateOrderStatusAsync(int orderId, string status)
        {
                var order =
                await _orderRepo.GetByIdAsync(orderId);

                 if (order == null)
                 {
                    throw new Exception("Order not found");
                 }

                  var allowedStatuses = new[]
                  {
                       "Pending",
                       "Processing",
                       "Shipped",
                       "Delivered",
                        "Cancelled"
                  };

              if (!allowedStatuses.Contains(status))
              {
                     throw new Exception("Invalid order status");
              }

            order.Status = status;

            await _orderRepo.SaveChangesAsync();
        }
    
    }
}
