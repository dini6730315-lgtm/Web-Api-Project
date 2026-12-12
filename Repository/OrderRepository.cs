using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Repository.Models;

namespace Repository
{
    public class OrderRepository : IOrderRepository
    {
        MyDataBaseContext db;


        public OrderRepository(MyDataBaseContext db)
        {
            this.db = db;
        }
        public async Task<Order> Post(Order order)
        {
            await db.Orders.AddAsync(order);
            await db.SaveChangesAsync();
            // Reload with the items' products, so the response can include product names.
            return await GetById(order.Id);
        }

        public async Task<Order> GetById(int id)
        {
            return await db.Orders
                .Include(order => order.OrderItems)
                .ThenInclude(item => item.Product)
                .FirstOrDefaultAsync(order => order.Id == id);
        }
    }
}
