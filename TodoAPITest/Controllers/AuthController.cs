using Microsoft.AspNetCore.Mvc;
using TodoAPITest.DTOs;
using TodoAPITest.Model;
using TodoAPITest.Services;

namespace TodoAPITest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserDto>> Register(UserDto request)
        {
            var user = await _authService.RegisterAsync(request);
            if (user == null) return BadRequest("Username already exists.");
            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<ActionResult<TokenResponseDto>> Login(UserDto request)
        {
            var result = await _authService.LoginAsync(request);
            if (result == null) return Unauthorized("Invalid username or password.");
            return Ok(result);
        }
    }
}