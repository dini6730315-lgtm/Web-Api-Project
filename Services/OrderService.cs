using Repository;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    //The assignment asks layer classes to be public: write public class OrderService
    internal class OrderService:IOrderService
    {
        IOrderRepository repository;

        public OrderService(IOrderRepository orderRepository)
        {
            repository = orderRepository;
        }

       
        public Order Post(Order order)
        {
            //The assignment asks all functions to use async/await and no blocking calls: return Task<Order> and await repository.Post(order) instead of .Result
            return repository.Post(order).Result;

        }
    }
}
