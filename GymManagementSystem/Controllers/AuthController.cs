using GymManagementSystem.DTOs;
using GymManagementSystem.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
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

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var token = await _authService
                .LoginAsync(dto);

            if (token == null)
            {
                return Unauthorized(
                    new
                    {
                        Success = false,
                        Message = "Invalid credentials"
                    });
            }

            return Ok(new
            {
                Success = true,
                Message = "Login successful",
                Data = token
            });
        }
    }
}
