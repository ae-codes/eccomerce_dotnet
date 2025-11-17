using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ecommerce_dotnet_api.Dtos.Payments;


namespace ecommerce_dotnet_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _payments;
        public PaymentsController(IPaymentService payments) => _payments = payments;

        [Authorize]
        [HttpPost("mock")]
        public async Task<IActionResult> Mock(MockPaymentDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var (success, tx) = await _payments.ProcessPaymentAsync(userId, dto.Amount);
            return Ok(new { success, transactionId = tx });
        }
    }
}
