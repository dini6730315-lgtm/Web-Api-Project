using Moq;
using Repository;
using Repository.Models;
using Services;

namespace Tests
{
    public class ProductServiceTests
    {
        [Fact]
        public async Task GetProduct_PassesFiltersAndReturnsPage()
        {
            var repository = new Mock<IProductRepository>();
            var products = new List<Product> { new Product { Id = 1 } };
            int?[] categoryIds = { 1, 2 };
            repository.Setup(r => r.GetProducts(5, 50, 2, 10, categoryIds, "pen")).ReturnsAsync((products, 11));
            var service = new ProductService(repository.Object);

            var (items, totalCount) = await service.GetProduct(5, 50, 2, 10, categoryIds, "pen");

            Assert.Same(products, items);
            Assert.Equal(11, totalCount);
        }
    }
}
