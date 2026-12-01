using Entities;
using Repository.Models;

namespace Repository
{
    public interface IUserRepository
    {
        //The assignment asks all public repository methods to be async and return Task or Task<T>: change this to Task<IEnumerable<string>> Get()
        IEnumerable<string> Get();
        Task<User> GetById(int id);
        Task<User> Post(User user);
        Task<User> PostLogin(Login login);
        Task<User> Put(User user);
    }
}