using ecommerce_dotnet_api.Data;
using ecommerce_dotnet_api.Models;


namespace ecommerce_dotnet_api.Repository
{
    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(AppDbContext ctx) : base(ctx) { }
    }
}
