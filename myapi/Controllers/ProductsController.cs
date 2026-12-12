using AutoMapper;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using Repository.Models;
using Services;

namespace myapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        IProductService _productService;
        IMapper _mapper;
        public ProductsController(IProductService productsService, IMapper mapper)
        {
            _productService = productsService;
            _mapper = mapper;
        }

        // position is the 1-based page number; skip is the page size.
        [HttpGet]
        public async Task<ActionResult<ProductPageResponseDTO>> GetProduct(
            int? minPrice, int? maxPrice, int position, int skip,
            [FromQuery] int?[] categoryIds, string? desc)
        {
            var result = await _productService.GetProduct(
                minPrice, maxPrice, position, skip, categoryIds, desc);

            List<ProductDTO> productsDtos =
                _mapper.Map<List<ProductDTO>>(result.Items);

            return Ok(new ProductPageResponseDTO(productsDtos, result.TotalCount));
        }
    }
}
