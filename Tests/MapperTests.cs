using AutoMapper;
using DTOs;
using Repository.Models;

namespace Tests
{
    public class MapperTests
    {
        private readonly IMapper _mapper = TestMapper.Create();

        [Fact]
        public void MapperProfile_IsValid()
        {
            TestMapper.CreateConfiguration().AssertConfigurationIsValid();
        }

        [Fact]
        public void Map_ProductToProductDTO_FlattensCategoryName()
        {
            var product = new Product { Id = 1, ProductName = "Pen", Price = 5m, Description = "Blue", Category = new Category { CategoryName = "Office" } };

            ProductDTO dto = _mapper.Map<ProductDTO>(product);

            Assert.Equal(new ProductDTO(1, "Pen", "Office", 5m, "Blue"), dto);
        }

        [Fact]
        public void Map_OrderItemToOrderItemResponseDTO_FlattensProductName()
        {
            var item = new OrderItem { Quantity = 3, Product = new Product { ProductName = "Pen" } };

            OrderItemResponseDTO dto = _mapper.Map<OrderItemResponseDTO>(item);

            Assert.Equal(new OrderItemResponseDTO("Pen", 3), dto);
        }

        [Fact]
        public void Map_UserRequestDTOToUser_CopiesAllFields()
        {
            var request = new UserRequestDTO("A", "B", "a@example.com", "Password1!");

            User user = _mapper.Map<User>(request);

            Assert.Equal(("A", "B", "a@example.com", "Password1!"), (user.FirstName, user.LastName, user.Email, user.Password));
        }

        [Fact]
        public void Map_OrderToOrderResponseDTO_MapsOrderSumAndDate()
        {
            var order = new Order
            {
                Id = 1,
                UserId = 2,
                Date = new DateOnly(2026, 1, 1),
                OrderSum = 99m,
                OrderItems = { new OrderItem { Quantity = 2, Product = new Product { ProductName = "Pen" } } }
            };

            OrderResponseDTO dto = _mapper.Map<OrderResponseDTO>(order);

            Assert.Equal(1, dto.Id);
            Assert.Equal(2, dto.UserId);
            Assert.Equal(new DateTime(2026, 1, 1), dto.Date);
            Assert.Equal(99m, dto.TotalSum);
            Assert.Equal(new OrderItemResponseDTO("Pen", 2), Assert.Single(dto.OrderItems));
        }

        [Fact]
        public void Map_OrderRequestDTOToOrder_MapsTotalSumDateAndItems()
        {
            var request = new OrderRequestDTO(0, 2, new DateTime(2026, 1, 1, 15, 30, 0), 99m,
                new List<OrderItemRequestDTO> { new OrderItemRequestDTO(5, 3) });

            Order order = _mapper.Map<Order>(request);

            Assert.Equal(2, order.UserId);
            Assert.Equal(new DateOnly(2026, 1, 1), order.Date);
            Assert.Equal(99m, order.OrderSum);
            OrderItem item = Assert.Single(order.OrderItems);
            Assert.Equal((5, 3), (item.ProductId, item.Quantity));
        }
    }
}
