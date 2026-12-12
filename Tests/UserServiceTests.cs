using Entities;
using Moq;
using Repository;
using Repository.Models;
using Services;

namespace Tests
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _repository = new Mock<IUserRepository>();
        private readonly UserService _service;

        public UserServiceTests()
        {
            _service = new UserService(_repository.Object);
        }

        [Fact]
        public async Task Post_ValidUser_ReturnsSavedUser()
        {
            var user = new User { Email = "a@example.com", FirstName = "A", LastName = "B", Password = "Password1!" };
            var saved = new User { Id = 7, Email = user.Email, FirstName = user.FirstName, LastName = user.LastName, Password = user.Password };
            _repository.Setup(r => r.Post(user)).ReturnsAsync(saved);

            User result = await _service.Post(user);

            Assert.Equal(7, result.Id);
            _repository.Verify(r => r.Post(user), Times.Once);
        }

        [Fact]
        public async Task Get_ValidLogin_ReturnsUserFromRepository()
        {
            var login = new Login { Email = "a@example.com", password = "Password1!" };
            var user = new User { Id = 1, Email = login.Email };
            _repository.Setup(r => r.PostLogin(login)).ReturnsAsync(user);

            User result = await _service.Get(login);

            Assert.Same(user, result);
        }

        [Fact]
        public async Task PostLogin_InvalidLogin_ReturnsNull()
        {
            var login = new Login { Email = "a@example.com", password = "wrong" };
            _repository.Setup(r => r.PostLogin(login)).ReturnsAsync((User)null!);

            User result = await _service.PostLogin(login);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsUser()
        {
            var user = new User { Id = 3 };
            _repository.Setup(r => r.GetById(3)).ReturnsAsync(user);

            User result = await _service.GetById(3);

            Assert.Same(user, result);
        }

        [Fact]
        public async Task GetById_MissingId_ReturnsNull()
        {
            _repository.Setup(r => r.GetById(It.IsAny<int>())).ReturnsAsync((User)null!);

            User result = await _service.GetById(99);

            Assert.Null(result);
        }

        [Fact]
        public async Task Put_ExistingUser_ReturnsUpdatedUser()
        {
            var user = new User { Id = 3 };
            _repository.Setup(r => r.Put(user)).ReturnsAsync(user);

            User result = await _service.Put(user);

            Assert.Same(user, result);
            _repository.Verify(r => r.Put(user), Times.Once);
        }

        [Theory]
        [InlineData("1234", 0)]
        [InlineData("correct horse battery staple Q7!", 4)]
        public void CheckPassword_ReturnsZxcvbnScore(string password, int expectedScore)
        {
            Assert.Equal(expectedScore, _service.CheckPassword(password));
        }
    }
}
