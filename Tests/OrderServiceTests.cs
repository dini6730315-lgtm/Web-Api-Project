using Moq;
using Repository;
using Repository.Models;
using Services;

namespace Tests
{
    public class OrderServiceTests
    {
        [Fact]
        public async Task Post_Order_ReturnsSavedOrder()
        {
            var repository = new Mock<IOrderRepository>();
            var order = new Order { UserId = 2, OrderSum = 10m };
            repository.Setup(r => r.Post(order)).ReturnsAsync(() => { order.Id = 9; return order; });
            var service = new OrderService(repository.Object);

            Order result = await service.Post(order);

            Assert.Equal(9, result.Id);
            repository.Verify(r => r.Post(order), Times.Once);
        }
    }
}
