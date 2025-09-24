using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TSVNET.Configs;
using TSVNET.Dtos;
using TSVNET.Models;
using TSVNET.Services;

namespace TSVNET.Controllers
{

    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {

        private readonly IUsersService _usersService;
        private readonly IMapper _mapper;

        public UsersController(IUsersService usersService, IMapper mapper)
        {
            _usersService = usersService;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<ActionResult<User>> CreateUser([FromBody] UserRequestDto userRequest)
        {
            var user = _mapper.Map<User>(userRequest);
            var created = await _usersService.CreateUser(user);
            return Ok(created);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            var users = await _usersService.GetAllUsers(null, null, null);
            return Ok(users);
        }

        [Authorize]
        [HttpGet]
        public IActionResult GetCurrentUser()
        {
            var user = HttpContext.User;

            if (user?.Identity?.IsAuthenticated != true)
            {
                return Unauthorized();
            }

            // Lấy claim từ token
            var userName = user.FindFirst(ClaimTypes.Name)?.Value;
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return Ok(new
            {
                UserName = userName,
                UserId = userId
            });
        }

    }
}
