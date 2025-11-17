
namespace ecommerce_dotnet_api.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!;
        public ICollection<CartItem>? Items { get; set; }
    }
}
