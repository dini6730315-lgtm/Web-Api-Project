using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using myapi.Controllers;
using Repository.Models;
using Services;

namespace Tests
{
    public class UsersControllerTests
    {
        private readonly Mock<IUserService> _service = new Mock<IUserService>();
        private readonly UsersController _controller;

        public UsersControllerTests()
        {
            _controller = new UsersController(_service.Object, NullLogger<UsersController>.Instance, TestMapper.Create());
        }

        [Fact]
        public async Task PostLoginAsync_ValidCredentials_ReturnsOkWithUserResponseDTO()
        {
            var user = new User { Id = 2, Email = "a@example.com", FirstName = "A", LastName = "B", Password = "Password1!" };
            _service.Setup(s => s.Get(It.Is<Login>(l => l.Email == "a@example.com" && l.password == "Password1!")))
                .ReturnsAsync(user);

            ActionResult<UserResponseDTO> result =
                await _controller.PostLoginAsync(new LoginUserRequestDTO("a@example.com", "Password1!"));

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(new UserResponseDTO(2, "A", "B", "a@example.com"), ok.Value);
        }

        [Fact]
        public async Task PostLoginAsync_InvalidCredentials_ReturnsUnauthorized()
        {
            _service.Setup(s => s.Get(It.IsAny<Login>())).ReturnsAsync((User)null!);

            ActionResult<UserResponseDTO> result =
                await _controller.PostLoginAsync(new LoginUserRequestDTO("a@example.com", "wrong"));

            Assert.IsType<UnauthorizedResult>(result.Result);
        }

        [Fact]
        public async Task Post_NewUser_ReturnsCreatedAtGetByIdWithoutPassword()
        {
            _service.Setup(s => s.Post(It.IsAny<User>())).ReturnsAsync((User u) => { u.Id = 5; return u; });

            ActionResult<UserResponseDTO> result =
                await _controller.Post(new UserRequestDTO("A", "B", "a@example.com", "Password1!"));

            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(UsersController.GetById), created.ActionName);
            Assert.Equal(5, created.RouteValues!["id"]);
            Assert.Equal(new UserResponseDTO(5, "A", "B", "a@example.com"), created.Value);
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsUserResponseDTO()
        {
            _service.Setup(s => s.GetById(3)).ReturnsAsync(new User { Id = 3, Email = "c@example.com", FirstName = "C", LastName = "D" });

            ActionResult<UserResponseDTO> result = await _controller.GetById(3);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(new UserResponseDTO(3, "C", "D", "c@example.com"), ok.Value);
        }

        [Fact]
        public async Task GetById_MissingId_ReturnsNotFound()
        {
            _service.Setup(s => s.GetById(It.IsAny<int>())).ReturnsAsync((User)null!);

            ActionResult<UserResponseDTO> result = await _controller.GetById(99);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Put_ExistingUser_UsesRouteIdAndReturnsOk()
        {
            _service.Setup(s => s.Put(It.Is<User>(u => u.Id == 3))).ReturnsAsync((User u) => u);

            ActionResult<UserResponseDTO> result =
                await _controller.Put(3, new UserRequestDTO("A", "B", "a@example.com", "Password1!"));

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(new UserResponseDTO(3, "A", "B", "a@example.com"), ok.Value);
        }

        [Fact]
        public async Task Put_MissingUser_ReturnsNotFound()
        {
            _service.Setup(s => s.Put(It.IsAny<User>())).ReturnsAsync((User)null!);

            ActionResult<UserResponseDTO> result =
                await _controller.Put(99, new UserRequestDTO("A", "B", "a@example.com", "Password1!"));

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public void Check_Password_ReturnsServiceScore()
        {
            _service.Setup(s => s.CheckPassword("pw")).Returns(1);

            ActionResult<int> result = _controller.Check("pw");

            Assert.Equal(1, result.Value);
        }
    }
}
