using ecommerce_dotnet_api.Models;

namespace ecommerce_dotnet_api.Interfaces
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId);
    }
}
