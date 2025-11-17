
using ecommerce_dotnet_api.Interfaces;
using ecommerce_dotnet_api.Models;

public interface ICartRepository : IGenericRepository<Cart>
{
    Task AddAsync(CartItem ci);
    void Remove(CartItem ci);
    void Update(CartItem existing);
}
