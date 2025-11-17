using ecommerce_dotnet_api.Models;
public interface ICartService
{
    Task<Cart> GetOrCreateCartAsync(string userId);
    Task AddToCartAsync(string userId, int productId, int qty);
    Task RemoveFromCartAsync(string userId, int cartItemId);
}
