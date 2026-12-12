using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository;
using Repository.Models;

namespace Services
{
    public class OrderService:IOrderService
    {
        IOrderRepository repository;

        public OrderService(IOrderRepository orderRepository)
        {
            repository = orderRepository;
        }


        public async Task<Order> Post(Order order)
        {
            return await repository.Post(order);

        }

        public async Task<Order> GetById(int id)
        {
            return await repository.GetById(id);
        }
    }
}
