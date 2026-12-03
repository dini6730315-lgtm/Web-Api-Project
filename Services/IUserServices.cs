using Entities;
using Repository.Models;

namespace Services
{
    public interface IUserService
    {
        IEnumerable<string> Get();
        User GetById(int id);
        User Post(User user);
        User PostLogin(Login login);
        //The assignment asks PUT to return Ok(): change void to IActionResult and return Ok() at the end
        void Put(User user);
    }
}