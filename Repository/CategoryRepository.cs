using ecommerce_dotnet_api.Data;
using ecommerce_dotnet_api.Models;

namespace ecommerce_dotnet_api.Repository
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext ctx) : base(ctx) { }
    }
}
