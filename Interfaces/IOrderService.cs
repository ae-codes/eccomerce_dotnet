
using ecommerce_dotnet_api.Models;
public interface IOrderService
{
    Task<Order> CreateOrderAsync(string userId);
    Task<Order?> GetByIdAsync(int id);
    Task<IEnumerable<Order>> GetByUserAsync(string userId);
}
