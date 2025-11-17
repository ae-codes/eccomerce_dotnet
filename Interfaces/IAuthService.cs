using System.Collections.Generic;
using System.Threading.Tasks;

namespace ecommerce_dotnet_api.Interfaces
{
    public interface IAuthService
    {
        Task<(bool success, string? token, List<string>? errors)> RegisterAsync(string email, string password);
        Task<(bool success, string? token, List<string>? errors)> LoginAsync(string email, string password);
    }
}
