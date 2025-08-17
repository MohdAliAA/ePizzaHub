using AAePizzaHub.Core.Contracts;
using AAePizzaHub.Models.ApiModels;
using AAePizzaHub.Models.ApiModels.Requests;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace AAePizzaHub.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest createUserRequest)
        {
            var user = await _userService.CreateUserRequestAsync(createUserRequest);
            
            return Ok(user);
        }

        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterUserRequest registerUserRequest)
        {
            var registeruser = await _userService.CreateRegisterRequestAsync(registerUserRequest);

            return Ok(registeruser);
        }
    }
}
