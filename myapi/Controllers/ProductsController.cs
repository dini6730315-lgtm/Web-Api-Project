using AutoMapper;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using Repository.Models;
using Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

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

        

        [HttpGet]
        public async Task<(List<ProductDTO> Items, int TotalCount)> GetProduct(
    int minPrice, int maxPrice, int position, int skip,
    int?[] categoryIds, string? desc)
        {
            var result = await _productService.GetProduct(
                minPrice, maxPrice, position, skip, categoryIds, desc);

            List<ProductDTO> productsDtos =
                _mapper.Map<List<ProductDTO>>(result.Items);

            return (productsDtos, result.TotalCount);
        }






        // PUT api/<ProductsController>/5

    }
}
