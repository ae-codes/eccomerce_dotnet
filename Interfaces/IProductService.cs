
using ecommerce_dotnet_api.Models;
public interface IProductService
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<Product> CreateAsync(Product p);
    Task UpdateAsync(Product p);
    Task DeleteAsync(int id);
}
