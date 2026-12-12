using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.Models;

namespace Repository
{
    public interface IOrderRepository
    {
        Task<Order> Post(Order order);
        Task<Order> GetById(int id);

    }
}
