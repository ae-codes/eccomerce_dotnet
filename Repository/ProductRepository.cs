using ecommerce_dotnet_api.Data;
using ecommerce_dotnet_api.Interfaces;
using ecommerce_dotnet_api.Models;
using ecommerce_dotnet_api.Repository;
using Microsoft.EntityFrameworkCore;

namespace ecommerce_dotnet_api.Repository
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext ctx) : base(ctx) { }

        public async Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId) =>
            await _db.Where(p => p.CategoryId == categoryId).ToListAsync();
    }
}
