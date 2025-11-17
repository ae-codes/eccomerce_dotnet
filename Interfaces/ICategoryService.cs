using ecommerce_dotnet_api.Models;
public interface ICategoryService
{
    Task<IEnumerable<Category>> GetAllAsync();
    Task<Category> CreateAsync(Category c);
}
