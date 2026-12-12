using DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using myapi.Controllers;
using Repository.Models;
using Services;

namespace Tests
{
    public class OrderControllerTests
    {
        private readonly Mock<IOrderService> _service = new Mock<IOrderService>();
        private readonly OrderController _controller;

        public OrderControllerTests()
        {
            _controller = new OrderController(_service.Object, NullLogger<OrderController>.Instance, TestMapper.Create());
        }

        [Fact]
        public async Task Post_ValidOrder_ReturnsCreatedAtGetById()
        {
            _service.Setup(s => s.Post(It.IsAny<Order>())).ReturnsAsync((Order o) => { o.Id = 8; return o; });
            var request = new OrderRequestDTO(0, 2, new DateTime(2026, 1, 1), 30m, new List<OrderItemRequestDTO>());

            ActionResult<OrderResponseDTO> result = await _controller.Post(request);

            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(OrderController.GetById), created.ActionName);
            Assert.Equal(8, created.RouteValues!["id"]);
            var dto = Assert.IsType<OrderResponseDTO>(created.Value);
            Assert.Equal((8, 2, 30m), (dto.Id, dto.UserId, dto.TotalSum));
        }

        [Fact]
        public async Task Post_ServiceReturnsNull_ReturnsBadRequest()
        {
            _service.Setup(s => s.Post(It.IsAny<Order>())).ReturnsAsync((Order)null!);
            var request = new OrderRequestDTO(0, 2, new DateTime(2026, 1, 1), 30m, new List<OrderItemRequestDTO>());

            ActionResult<OrderResponseDTO> result = await _controller.Post(request);

            Assert.IsType<BadRequestResult>(result.Result);
        }

        [Fact]
        public async Task GetById_MissingOrder_ReturnsNotFound()
        {
            _service.Setup(s => s.GetById(It.IsAny<int>())).ReturnsAsync((Order)null!);

            ActionResult<OrderResponseDTO> result = await _controller.GetById(99);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetById_ExistingOrder_ReturnsOrderWithProductNames()
        {
            var order = new Order
            {
                Id = 4,
                UserId = 2,
                Date = new DateOnly(2026, 1, 1),
                OrderSum = 15m,
                OrderItems = { new OrderItem { Quantity = 3, Product = new Product { ProductName = "Pen" } } }
            };
            _service.Setup(s => s.GetById(4)).ReturnsAsync(order);

            ActionResult<OrderResponseDTO> result = await _controller.GetById(4);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var dto = Assert.IsType<OrderResponseDTO>(ok.Value);
            Assert.Equal(new OrderItemResponseDTO("Pen", 3), Assert.Single(dto.OrderItems));
        }
    }
}
