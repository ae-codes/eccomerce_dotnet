public interface IAuthService
{
    Task<(bool success, string token, object? errors)> RegisterAsync(string email, string password);
    Task<(bool success, string token)> LoginAsync(string email, string password);
}
