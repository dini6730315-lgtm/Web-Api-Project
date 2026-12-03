using Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public interface IOrderService
    {
        //The assignment asks all functions to use async/await: return Task<Order>
        Order Post(Order order);
    }
}
