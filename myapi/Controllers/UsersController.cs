using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Repository.Models;
using Services;

namespace myapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class UsersController : ControllerBase
    {
        IUserService _userService;
        ILogger<UsersController> _logger;
        IMapper _mapper;

        public UsersController(IUserService usersService, ILogger<UsersController> logger, IMapper mapper)
        {
            _userService = usersService;
            _logger = logger;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponseDTO>> GetById(int id)
        {
            User user = await _userService.GetById(id);
            if (user == null)
                return NotFound();
            return Ok(_mapper.Map<User, UserResponseDTO>(user));
        }

        [HttpPost]
        public async Task<ActionResult<UserResponseDTO>> Post([FromBody] UserRequestDTO userRequestDTO)
        {
            User user = _mapper.Map<UserRequestDTO, User>(userRequestDTO);
            user = await _userService.Post(user);
            UserResponseDTO userDTO = _mapper.Map<User, UserResponseDTO>(user);
            _logger.LogInformation("Registered user {UserId}", user.Id);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, userDTO);
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserResponseDTO>> PostLoginAsync([FromBody] LoginUserRequestDTO loginUserRequestDTO)
        {
            Login loginUser = _mapper.Map<LoginUserRequestDTO, Login>(loginUserRequestDTO);
            _logger.LogInformation("Login attempted with email {Email}", loginUser.Email);
            var user = await _userService.Get(loginUser);
            if (user == null)
                return Unauthorized();
            UserResponseDTO userDTO = _mapper.Map<User, UserResponseDTO>(user);
            return Ok(userDTO);
        }

        // Returns a password strength score from 0 (weak) to 4 (strong).
        [HttpPost("check")]
        public ActionResult<int> Check([FromBody] string password)
        {
            return _userService.CheckPassword(password);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UserResponseDTO>> Put(int id, [FromBody] UserRequestDTO userRequestDTO)
        {
            User user = _mapper.Map<UserRequestDTO, User>(userRequestDTO);
            user.Id = id;
            User updated = await _userService.Put(user);
            if (updated == null)
                return NotFound();
            _logger.LogInformation("Updated user {UserId}", id);
            return Ok(_mapper.Map<User, UserResponseDTO>(updated));
        }
    }
}
