using ecommerce_dotnet_api.Interfaces;
using ecommerce_dotnet_api.Models;


namespace ecommerce_dotnet_api.Service
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository repo) => _repo = repo;

        public async Task<Product> CreateAsync(Product p) { await _repo.AddAsync(p); await _repo.SaveChangesAsync(); return p; }
        public async Task DeleteAsync(int id) { var p = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException("Not found"); _repo.Remove(p); await _repo.SaveChangesAsync(); }
        public async Task<IEnumerable<Product>> GetAllAsync() => await _repo.GetAllAsync();
        public async Task<Product?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);
        public async Task UpdateAsync(Product p) { _repo.Update(p); await _repo.SaveChangesAsync(); }
    }
}
