
using ecommerce_dotnet_api.Models;
public interface IReviewService
{
    Task AddReviewAsync(Review review);
    Task<IEnumerable<Review>> GetByProductAsync(int productId);
}
