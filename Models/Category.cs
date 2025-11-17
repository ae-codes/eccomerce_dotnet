
namespace ecommerce_dotnet_api.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public ICollection<Product>? Products { get; set; }
    }
}
