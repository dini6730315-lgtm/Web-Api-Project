using Entities;
//using Syncfusion.XForms.Android.Core;
using System.Text.Json;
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


        public User GetById(int id)
        {
            return repository.GetById(id).Result;
        }
        // PUT api/<UsersController>/5

        //public int Check( string password)
        //{
        //    //var results = Core.EvaluatePassword(password);
        //    //return results.Score;
        //}
        public void Put(User user)
        {
            repository.Put(user);
        }
    }
}
