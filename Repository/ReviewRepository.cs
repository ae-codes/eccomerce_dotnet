using ecommerce_dotnet_api.Data;
using ecommerce_dotnet_api.Models;


namespace ecommerce_dotnet_api.Repository
{
    public class ReviewRepository : GenericRepository<Review>, IReviewRepository
    {
        public ReviewRepository(AppDbContext ctx) : base(ctx) { }
    }
}
