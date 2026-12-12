using DTOs;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using myapi.Controllers;
using Repository.Models;
using Services;

namespace Tests
{
    public class CategoryControllerTests
    {
        [Fact]
        public async Task GetCategory_ServiceReturnsCategories_ReturnsMappedDTOs()
        {
            var service = new Mock<ICategoryService>();
            service.Setup(s => s.GetCategory()).ReturnsAsync(new List<Category>
            {
                new Category { Id = 1, CategoryName = "Books" },
                new Category { Id = 2, CategoryName = "Games" }
            });
            var controller = new CategoryController(service.Object, NullLogger<CategoryController>.Instance, TestMapper.Create());

            List<CategoryDTO> result = await controller.GetCategory();

            Assert.Equal(new[] { new CategoryDTO(1, "Books"), new CategoryDTO(2, "Games") }, result);
        }
    }
}
