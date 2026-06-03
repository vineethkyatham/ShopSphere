using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopSphere.Application.DTOs.Cart;
using ShopSphere.Application.Interfaces.Services;
using System.Security.Claims;

namespace ShopSphere.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _service;

        public CartController(ICartService service)
        {
            _service = service;
        }
        [HttpPost("items")]
        public async Task<IActionResult> AddItem(
        AddToCartDto dto)
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!
                    .Value);

            await _service.AddToCartAsync(
                userId,
                dto);

            return Ok("Added to cart");
        }
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!
                    .Value);

            var cart =
                await _service.GetCartAsync(userId);

            return Ok(cart);
        }

        [HttpPut("items/{productId}")]
        public async Task<IActionResult> UpdateItem(int productId, UpdateCartItemDto dto)
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!
                    .Value);

            await _service.UpdateCartItemAsync(
                userId,
                productId,
                dto.Quantity);

            return Ok("Cart updated");
        }

        [HttpDelete("items/{productId}")]
        public async Task<IActionResult> RemoveItem( int productId)
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!
                    .Value);

            await _service.RemoveCartItemAsync(
                userId,
                productId);

            return Ok("Item removed");
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout()
        {
            var userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!
                    .Value);

            await _service.CheckoutAsync(userId);

            return Ok("Checkout completed successfully");
        }
    }
}
