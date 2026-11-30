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
        IProductService productService;
        public ProductsController(IProductService _productServices)
        {
            productService = _productServices;
        }
        [HttpGet]
        public async Task<(List<Product> Items, int TotalCount)> GetProduct(int minPrice, int maxPrice, int position, int skip, int?[] categoryIds, string? desc)
        {
            return await productService.GetProduct(minPrice, maxPrice, position, skip, categoryIds, desc);
        }
    
       
      

       

        // PUT api/<ProductsController>/5
   
    }
}
