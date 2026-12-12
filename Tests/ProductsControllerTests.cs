using DTOs;
using Microsoft.AspNetCore.Mvc;
using Moq;
using myapi.Controllers;
using Repository.Models;
using Services;

namespace Tests
{
    public class ProductsControllerTests
    {
        [Fact]
        public async Task GetProduct_ServiceReturnsPage_ReturnsMappedItemsAndTotal()
        {
            var service = new Mock<IProductService>();
            var products = new List<Product>
            {
                new Product { Id = 1, ProductName = "Pen", Price = 5m, Description = "Blue pen", Category = new Category { CategoryName = "Office" } }
            };
            int?[] categoryIds = { 1 };
            service.Setup(s => s.GetProduct(null, 10, 1, 20, categoryIds, null)).ReturnsAsync((products, 42));
            var controller = new ProductsController(service.Object, TestMapper.Create());

            ActionResult<ProductPageResponseDTO> result = await controller.GetProduct(null, 10, 1, 20, categoryIds, null);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var page = Assert.IsType<ProductPageResponseDTO>(ok.Value);
            Assert.Equal(42, page.TotalCount);
            Assert.Equal(new ProductDTO(1, "Pen", "Office", 5m, "Blue pen"), Assert.Single(page.Items));
        }
    }
}
