using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ecommerce_dotnet_api.Service
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<IdentityUser> _um;
        private readonly IConfiguration _cfg;
        public AuthService(UserManager<IdentityUser> um, IConfiguration cfg) { _um = um; _cfg = cfg; }

        public async Task<(bool success, string token, object? errors)> RegisterAsync(string email, string password)
        {
            var user = new IdentityUser { UserName = email, Email = email };
            var res = await _um.CreateAsync(user, password);
            if (!res.Succeeded) return (false, string.Empty, res.Errors.Select(e => e.Description));
            var token = GenerateToken(user);
            return (true, token, null);
        }

        public async Task<(bool success, string token)> LoginAsync(string email, string password)
        {
            var user = await _um.FindByEmailAsync(email); if (user == null) return (false, string.Empty);
            var ok = await _um.CheckPasswordAsync(user, password); if (!ok) return (false, string.Empty);
            return (true, GenerateToken(user));
        }

        private string GenerateToken(IdentityUser user)
        {
            var jwt = _cfg.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[] { new Claim(JwtRegisteredClaimNames.Sub, user.UserName ?? ""), new Claim(ClaimTypes.NameIdentifier, user.Id) };
            var token = new JwtSecurityToken(jwt["Issuer"], jwt["Audience"], claims, expires: DateTime.UtcNow.AddMinutes(double.Parse(jwt["ExpiresMinutes"])), signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
