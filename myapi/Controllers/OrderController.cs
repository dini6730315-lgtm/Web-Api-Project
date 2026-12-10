using AutoMapper;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using Repository.Models;
using Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace myapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        IOrderService _orderService;
        ILogger<OrderController> _logger;
        IMapper _mapper;
        public OrderController(IOrderService orderService, ILogger<OrderController> logger, IMapper mapper)
        {
            _orderService = orderService;
            _logger = logger;
            _mapper = mapper;
        }




        [HttpPost]
        public async Task<ActionResult<Order>> Post([FromBody] OrderDTORequest orderRequestDTO)
        {
            Order order = _mapper.Map<OrderDTORequest, Order>(orderRequestDTO);
            order = await _orderService.Post(order);
            if (order == null)
                return BadRequest();
            OrderDTOResponse orderResponseDTO = _mapper.Map<Order, OrderDTOResponse>(order);
            _logger.LogInformation($"Added order number: {order.Id}, by user number: {order.UserId} ");
            return CreatedAtAction(nameof(Get), new { id = orderResponseDTO.id }, orderResponseDTO);

        }

        // GET: api/<OrderController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

     
    }
}
