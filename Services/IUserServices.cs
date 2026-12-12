using Entities;
using Repository.Models;

namespace Services
{
    public interface IUserService
    {
        Task<User> Get(Login loginUser);
        Task<User> GetById(int id);
        Task<User> Post(User user);
        Task<User> PostLogin(Login login);
        Task<User> Put(User user);
        int CheckPassword(string password);
    }
}
