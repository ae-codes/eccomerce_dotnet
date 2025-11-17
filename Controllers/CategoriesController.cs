using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AutoMapper;

using ecommerce_dotnet_api.Dtos.Categories;

namespace ecommerce_dotnet_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _svc;
        private readonly IMapper _mapper;
        public CategoriesController(ICategoryService svc, IMapper mapper) { _svc = svc; _mapper = mapper; }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(_mapper.Map<IEnumerable<CategoryDto>>(await _svc.GetAllAsync()));

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(CategoryCreateDto dto)
        {
            var cat = _mapper.Map<ecommerce_dotnet_api.Models.Category>(dto);
            var created = await _svc.CreateAsync(cat);
            return CreatedAtAction(nameof(GetAll), new { id = created.Id }, _mapper.Map<CategoryDto>(created));
        }
    }
}
