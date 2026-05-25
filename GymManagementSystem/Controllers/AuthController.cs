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
            var result = await _authService.LoginAsync(dto);

            if (result == null || !result.Success)
                return Unauthorized(new
                {
                    Success = false,
                    Message = result?.Message ?? "Invalid credentials"
                });

            // Store token in HttpOnly cookie
            Response.Cookies.Append("AuthToken", result.Token!, new CookieOptions
            {
                HttpOnly = true,      
                Secure = true,     
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(1)
            });

            return Ok(new
            {
                Success = true,
                Message = result.Message
            });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("AuthToken");

            return Ok(new { Success = true, Message = "Logged out successfully" });
        }
    }
}
