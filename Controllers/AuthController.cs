using ecommerce_dotnet_api.Dtos.Auth;
using ecommerce_dotnet_api.Interfaces; // <-- If IAuthService is inside Interfaces folder
using ecommerce_dotnet_api.Service;   // <-- Make sure this matches your folder
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ecommerce_dotnet_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var result = await _auth.RegisterAsync(dto.Email, dto.Password);

            if (!result.success)
                return BadRequest(new { errors = result.errors });

            return Ok(new { token = result.token });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _auth.LoginAsync(dto.Email, dto.Password);

            if (!result.success)
                return Unauthorized(new { errors = result.errors });

            return Ok(new { token = result.token });
        }
    }
}
