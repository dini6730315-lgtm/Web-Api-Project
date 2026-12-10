using System.Text.Json;
using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Repository.Models;
using Services;
using Xamarin.Forms;
using Zxcvbn;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace APIproj.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
  
    public class UsersController : ControllerBase
    {
        IUserService _userService;
        ILogger<UsersController> _logger;
        IMapper _mapper;
        IConfiguration _configuration;
      
        //  IUserService userService;
        // private readonly ILogger<UsersController> logger;
        public UsersController(IUserService usersService,  IConfiguration configuration, ILogger<UsersController> logger, IMapper mapper)
        {
            _userService = usersService;
            _configuration = configuration;
            _logger = logger;
            _mapper = mapper;
        }
        // GET: api/<UsersController>
        [HttpGet]
        public IEnumerable<string> Get()
        {

            return new string[] { "Dini", "Rubinshtein" };
        }


        
        [HttpPost]
        public async Task<ActionResult<UserResponseDTO>> Post([FromBody] User user)
        {
          
            user = await _userService.Post(user);
            return CreatedAtAction(nameof(Get), new { id = user.Id}, user);
        }
        [HttpPost("login")]
        public async Task<ActionResult<UserResponseDTO>> PostLoginAsync([FromBody] LoginUserRequestDTO loginUserRequestDTO)
        {
            Login loginUser = _mapper.Map<LoginUserRequestDTO, Login>(loginUserRequestDTO);
            var user = await _userService.Get(loginUser);
            if (user == null)
                return NoContent();
            UserResponseDTO userDTO = _mapper.Map<User, UserResponseDTO>(user);
            _logger.LogInformation($"Login attempted with user name: {loginUser.Email} ");
            return Ok(userDTO);
        }
       // [HttpPost("check")]
        //public ActionResult<int> Check([FromBody] string password)
        //{
        //   //return userService.Check(password);
        //}
        [HttpGet("{id}")]
        public ActionResult<User> GetById([FromBody] int id)
        {
           return _userService.GetById(id);
        }
        // PUT api/<UsersController>/5

        [HttpPut]
            public void Put([FromBody] User user)
            {
             _userService.Put(user);    
        }

         
        }
    }

