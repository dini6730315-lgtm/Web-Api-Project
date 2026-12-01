using Entities;
using Repository.Models;
using System.Text.Json;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;
namespace Repository
{
    public class UserRepository : IUserRepository
    {         private readonly int numberOfUsers=0;
        MyDataBaseContext db;
       

        public UserRepository(MyDataBaseContext db)
        {
            this.db = db;
        }
        public IEnumerable<string> Get()
        {
            return new string[] { "Dini", "Rubinshtein" };
        }
        //Why does POST return 500? Check what is saved here and what the database needs; the app's log shows the cause
        public async Task<User> Post(User user)
        {           
            await db.Users.AddAsync(user);
            await db.SaveChangesAsync();
            return user;
        }
        public async Task<User> PostLogin(Login login)
        {
            var user = await db.Users.FirstOrDefaultAsync(x=>x.Password==login.password && x.Password == login.password);
            //var userName = await db.Users.FindAsync(login.userName);
            //Why does login crash when no user has this email? user is null here: check it before reading user.Password. Should a wrong password return NoContent (204), as the assignment asks?
            if (user.Password == login.password && login.userName == user.Email)
            {
                return user;
            }
            return null;
        }


        //Why does GET by id of a missing user return 415 instead of NotFound or NoContent? It should return NotFound or NoContent when no user has this id
        public async Task<User> GetById(int id)
        {
            var user = await db.Users.FindAsync(id);            
            return user;
        }
        // PUT api/<UsersController>/5


        public async Task<User> Put(User user)
        {
            var userToUpdate = await db.Users.FindAsync(user.Id);
            if (userToUpdate != null) {
                db.Users.Entry(userToUpdate).CurrentValues.SetValues(user);
                await db.SaveChangesAsync();
                return user;
            }
            return null;               
        }
    }
}
