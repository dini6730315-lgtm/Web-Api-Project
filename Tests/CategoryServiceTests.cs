using Moq;
using Repository;
using Repository.Models;
using Services;

namespace Tests
{
    public class CategoryServiceTests
    {
        [Fact]
        public async Task GetCategory_ReturnsRepositoryCategories()
        {
            var repository = new Mock<ICategoryRepository>();
            var categories = new List<Category> { new Category { Id = 1, CategoryName = "Books" } };
            repository.Setup(r => r.GetCategory()).ReturnsAsync(categories);
            var service = new CategoryService(repository.Object);

            List<Category> result = await service.GetCategory();

            Assert.Same(categories, result);
        }
    }
}
