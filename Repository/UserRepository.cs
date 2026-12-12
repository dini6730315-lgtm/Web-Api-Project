using Entities;
using Repository.Models;
using Microsoft.EntityFrameworkCore;
namespace Repository
{
    public class UserRepository : IUserRepository
    {
        MyDataBaseContext db;


        public UserRepository(MyDataBaseContext db)
        {
            this.db = db;
        }
        public async Task<User> Post(User user)
        {
            await db.Users.AddAsync(user);
            await db.SaveChangesAsync();
            return user;
        }
        public async Task<User> PostLogin(Login login)
        {
            var user = await db.Users.FirstOrDefaultAsync(x => x.Email == login.Email);
            if (user != null && user.Password == login.password)
            {
                return user;
            }
            return null;
        }


        public async Task<User> GetById(int id)
        {
            var user = await db.Users.FindAsync(id);
            return user;
        }


        public async Task<User> Put(User user)
        {
            var userToUpdate = await db.Users.FindAsync(user.Id);
            if (userToUpdate != null) {
                db.Users.Entry(userToUpdate).CurrentValues.SetValues(user);
                await db.SaveChangesAsync();
                return userToUpdate;
            }
            return null;
        }
    }
}
