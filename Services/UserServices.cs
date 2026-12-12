using Entities;
using Repository;
using Repository.Models;
namespace Services
{
    public class UserService : IUserService
    {
        IUserRepository repository;

        public UserService(IUserRepository userRepository)
        {
            repository = userRepository;
        }

        public async Task<User> Get(Login loginUser)
        {
            return await repository.PostLogin(loginUser);
        }
        public async Task<User> Post(User user)
        {
            return await repository.Post(user);

        }

        public async Task<User> PostLogin(Login login)
        {

            return  await repository.PostLogin(login);

        }


        public async Task<User> GetById(int id)
        {
            return await repository.GetById(id);
        }

        // Password strength score from 0 (weak) to 4 (strong).
        public int CheckPassword(string password)
        {
            return Zxcvbn.Core.EvaluatePassword(password ?? "").Score;
        }

        public async Task<User> Put(User user)
        {
            return await repository.Put(user);
        }
    }
}
