using ecommerce_dotnet_api.Models;
using ecommerce_dotnet_api.Repository;

namespace ecommerce_dotnet_api.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repo;
        public CategoryService(ICategoryRepository repo) => _repo = repo;
        public async Task<Category> CreateAsync(Category c) { await _repo.AddAsync(c); await _repo.SaveChangesAsync(); return c; }
        public async Task<IEnumerable<Category>> GetAllAsync() => await _repo.GetAllAsync();
    }
}
