using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ecommerce_dotnet_api.Dtos.Auth;


namespace ecommerce_dotnet_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        public AuthController(IAuthService auth) => _auth = auth;

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var res = await _auth.RegisterAsync(dto.Email, dto.Password);
            if (!res.success) return BadRequest(res.errors);
            return Ok(new { token = res.token });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var res = await _auth.LoginAsync(dto.Email, dto.Password);
            if (!res.success) return Unauthorized();
            return Ok(new { token = res.token });
        }
    }
}
