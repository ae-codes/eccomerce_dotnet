using System.Security.Claims;

namespace ecommerce_dotnet_api.Extensions
{
    public static class HttpContextExtensions
    {
        public static string? GetUserId(this ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}
