using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using AutoMapper;

using ecommerce_dotnet_api.Dtos.Reviews;

namespace ecommerce_dotnet_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviews;
        private readonly IMapper _mapper;
        public ReviewsController(IReviewService reviews, IMapper mapper) { _reviews = reviews; _mapper = mapper; }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Add(ReviewCreateDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var review = _mapper.Map<ecommerce_dotnet_api.Models.Review>(dto);
            review.UserId = userId;
            await _reviews.AddReviewAsync(review);
            return Ok();
        }

        [HttpGet("product/{productId:int}")]
        public async Task<IActionResult> ByProduct(int productId) => Ok(await _reviews.GetByProductAsync(productId));
    }
}
