using Microsoft.AspNetCore.Mvc;
using Entities;
using System.Text.Json;
using Zxcvbn;
using Services;
using Repository.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace APIproj.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
  
    public class UsersController : ControllerBase
    {
        static int number = 1;
        IUserService userService;
        private readonly ILogger<UsersController> logger;
        public UsersController(ILogger<UsersController> logger,IUserService _userServices)
        {
            userService = _userServices;
            this.logger = logger;
        }
        // GET: api/<UsersController>
        [HttpGet]
        public IEnumerable<string> Get()
        {

            return new string[] { "Dini", "Rubinshtein" };
        }


        
        [HttpPost]
        public ActionResult<User> Post([FromBody] User user)
        {
            user.Id = number++;
            user = userService.Post(user);
            return CreatedAtAction(nameof(Get), new { id = user.Id}, user);
        }
        [HttpPost("login")]
        public ActionResult<User> PostLogin([FromBody] Login login)
        {
            logger.LogInformation($"Login attempted with userName: {login.userName} and password:{login.password}");
           return userService.PostLogin(login);
           
        }
       // [HttpPost("check")]
        //public ActionResult<int> Check([FromBody] string password)
        //{
        //   //return userService.Check(password);
        //}
        [HttpGet("{id}")]
        public ActionResult<User> GetById([FromBody] int id)
        {
           return userService.GetById(id);
        }
        // PUT api/<UsersController>/5

        [HttpPut]
            public void Put([FromBody] User user)
            {
             userService.Put(user);    
        }

         
        }
    }

