using Repository;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    internal class OrderService:IOrderService
    {
        IOrderRepository repository;

        public OrderService(IOrderRepository orderRepository)
        {
            repository = orderRepository;
        }

       
        public Order Post(Order order)
        {
            //Why is .Result used here? The assignment asks for no blocking calls: make the service method async and await the repository
            return repository.Post(order).Result;

        }
    }
}
