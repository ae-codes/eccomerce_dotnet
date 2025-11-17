using ecommerce_dotnet_api.Data;
using ecommerce_dotnet_api.Models;

namespace ecommerce_dotnet_api.Repository
{
    public class CartRepository : GenericRepository<Cart>, ICartRepository
    {
        public CartRepository(AppDbContext ctx) : base(ctx) { }

        public Task AddAsync(CartItem ci)
        {
            throw new NotImplementedException();
        }

        public void Remove(CartItem ci)
        {
            throw new NotImplementedException();
        }

        public void Update(CartItem existing)
        {
            throw new NotImplementedException();
        }
    }
}
