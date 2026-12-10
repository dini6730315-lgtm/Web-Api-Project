using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Repository;
using Repository.Models;

namespace Services
{
    internal class OrderService:IOrderService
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
    }
}
