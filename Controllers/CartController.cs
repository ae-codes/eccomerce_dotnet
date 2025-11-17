using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ecommerce_dotnet_api.Dtos.Cart;


namespace ecommerce_dotnet_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cart;
        public CartController(ICartService cart) => _cart = cart;

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var cart = await _cart.GetOrCreateCartAsync(userId);
            return Ok(cart);
        }

        [Authorize]
        [HttpPost("add")]
        public async Task<IActionResult> Add(AddToCartDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await _cart.AddToCartAsync(userId, dto.ProductId, dto.Quantity);
            return Ok();
        }

        [Authorize]
        [HttpDelete("item/{id:int}")]
        public async Task<IActionResult> Remove(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await _cart.RemoveFromCartAsync(userId, id);
            return NoContent();
        }
    }
}
