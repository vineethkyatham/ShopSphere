using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopSphere.Application.DTOs.Orders;
using ShopSphere.Application.Interfaces.Repositories;
using System.Security.Claims;

namespace ShopSphere.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _service;
        public OrdersController(IOrderService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            CreateOrderDto dto)
        {
            var userId = int.Parse(
                 User.FindFirst(ClaimTypes.NameIdentifier)!
                 .Value);

            await _service.CreateOrderAsync(userId, dto);

            return Ok("Order placed successfully");
        }
        [HttpGet("my-orders")]
        public async Task<IActionResult> MyOrders()
        {
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
            {
                return Unauthorized();
            }

            var userId = int.Parse(userIdClaim.Value);

            var orders =
                await _service.GetMyOrdersAsync(userId);

            return Ok(orders);
        }
        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateOrderStatusDto dto)
        {
            await _service.UpdateOrderStatusAsync(
                id,
                dto.Status);

            return Ok("Order status updated successfully");
        }
    }
}
