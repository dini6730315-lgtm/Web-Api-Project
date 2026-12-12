using AutoMapper;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using Repository.Models;
using Services;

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

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderResponseDTO>> GetById(int id)
        {
            Order order = await _orderService.GetById(id);
            if (order == null)
                return NotFound();
            return Ok(_mapper.Map<Order, OrderResponseDTO>(order));
        }

        [HttpPost]
        public async Task<ActionResult<OrderResponseDTO>> Post([FromBody] OrderRequestDTO orderRequestDTO)
        {
            Order order = _mapper.Map<OrderRequestDTO, Order>(orderRequestDTO);
            order = await _orderService.Post(order);
            if (order == null)
                return BadRequest();
            OrderResponseDTO orderResponseDTO = _mapper.Map<Order, OrderResponseDTO>(order);
            _logger.LogInformation("Added order {OrderId} for user {UserId}", order.Id, order.UserId);
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, orderResponseDTO);
        }
    }
}
