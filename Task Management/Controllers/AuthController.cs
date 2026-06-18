using Microsoft.AspNetCore.Mvc;
using Task_Management.Models;
using Task_Management.Services;

namespace Task_Management.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IJwtService _jwtService;

        public AuthController(IUserService userService, IJwtService jwtService)
        {
            _userService = userService;
            _jwtService = jwtService;
        }

        // Register User
        [HttpPost("register")]
        public IActionResult Register(RegisterModel model)
        {
            var user = _userService.Register(model);

            return Ok(new
            {
                Message = "User Registered Successfully",
                User = user
            });
        }

        // Login User
        [HttpPost("login")]
        public IActionResult Login(LoginModel model)
        {
            var user = _userService.Login(model);

            if (user == null)
            {
                return Unauthorized(new
                {
                    Message = "Invalid Username or Password"
                });
            }

            var token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                Message = "Login Successful",
                Token = token
            });
        }
    }
}