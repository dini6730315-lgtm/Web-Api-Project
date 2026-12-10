using Entities;
using Repository.Models;

namespace Services
{
    public interface IUserService
    {
        Task<User> Get(Login loginUser);
        User GetById(int id);
       Task<User> Post(User user);
        Task<User> PostLogin(Login login);
        void Put(User user);
    }
}