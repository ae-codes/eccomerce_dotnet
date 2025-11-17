using ecommerce_dotnet_api.Models;

using ecommerce_dotnet_api.Repository;

namespace ecommerce_dotnet_api.Service
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _repo;
        public ReviewService(IReviewRepository repo) => _repo = repo;
        public async Task AddReviewAsync(Review review) { await _repo.AddAsync(review); await _repo.SaveChangesAsync(); }
        public async Task<IEnumerable<Review>> GetByProductAsync(int productId) => (await _repo.GetAllAsync()).Where(r => r.ProductId == productId);
    }
}
