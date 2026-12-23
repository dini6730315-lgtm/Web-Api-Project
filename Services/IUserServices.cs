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
        //The assignment asks all functions to use async/await: return Task<...> instead of int
        int CheckPassword(string password);
    }
}
