using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ecommerce_dotnet_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orders;
        private readonly IPaymentService _payments;
        public OrdersController(IOrderService orders, IPaymentService payments) { _orders = orders; _payments = payments; }

        [Authorize]
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var order = await _orders.CreateOrderAsync(userId);
            var (success, tx) = await _payments.ProcessPaymentAsync(userId, order.Total);
            if (!success) return BadRequest(new { message = "Payment failed" });
            return Ok(new { orderId = order.Id, transactionId = tx });
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> MyOrders()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var list = await _orders.GetByUserAsync(userId);
            return Ok(list);
        }
    }
}
