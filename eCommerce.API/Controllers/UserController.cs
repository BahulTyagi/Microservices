using eCommerce.Core.DTO;
using eCommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserController : Controller
    {

        private readonly IUsersService _usersService;

        public UserController(IUsersService usersService)
        {
            _usersService = usersService;
        }   

        [HttpPost("register")]
        public async Task<IActionResult> register(RegisterRequest rg)
        {
            if (rg == null)
            {
                return BadRequest("Invalid registration request");
            }

            AuthenticationResponse? resp=await _usersService.RegisterUser(rg);

            if (resp == null)
            {
                return BadRequest("Registration failed");
            }
            else 
            {
                return Ok(HttpContext.Response);
            }
        }

        [HttpGet("login")]
        public async Task<IActionResult> login([FromBody] LoginRequest rg)
        {
            if (rg == null)
            { 
                return BadRequest("Invalid login request");
            }

            AuthenticationResponse? resp = await _usersService.LoginUser(rg);
            if (resp == null)
            {
                return Unauthorized("Login failed");
            }
            else 
            {
                return Ok(resp);
            }
        }
    }
}
