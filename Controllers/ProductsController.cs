using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AutoMapper;
using ecommerce_dotnet_api.Dtos.Products;

namespace ecommerce_dotnet_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _svc;
        private readonly IMapper _mapper;
        public ProductsController(IProductService svc, IMapper mapper) { _svc = svc; _mapper = mapper; }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _svc.GetAllAsync();
            return Ok(_mapper.Map<IEnumerable<ProductDto>>(items));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _svc.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<ProductDto>(item));
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(ProductCreateDto dto)
        {
            var entity = _mapper.Map<ecommerce_dotnet_api.Models.Product>(dto);
            var created = await _svc.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, _mapper.Map<ProductDto>(created));
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, ProductUpdateDto dto)
        {
            if (id != dto.Id) return BadRequest();
            var entity = _mapper.Map<ecommerce_dotnet_api.Models.Product>(dto);
            await _svc.UpdateAsync(entity);
            return NoContent();
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _svc.DeleteAsync(id);
            return NoContent();
        }
    }
}
