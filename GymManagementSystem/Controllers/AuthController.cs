using GymManagementSystem.Services;
using System.Security.Cryptography;
using System.Text;
using GymManagementSystem.DTOs;
using GymManagementSystem.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        private readonly IConfiguration _config;
        private readonly JwtHelper _jwtHelper;

        public AuthController(AuthService authService, IConfiguration config, JwtHelper jwtHelper)
        {
            _authService = authService;
            _config = config;
            _jwtHelper = jwtHelper;
        }

        [HttpPost("change-password")]
        [Authorize(Roles = Roles.Gym)]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            if (!await _authService.ChangePasswordAsync(User.UserId(), dto))
                return BadRequest(new { Success = false, Message = "Current password is wrong" });

            return Ok(new { Success = true, Message = "Password changed. Log in again." });
        }

        // Disabled until PlatformAdmin:Password is set (user-secrets or env var, not appsettings.json).
        [HttpPost("admin-login")]
        [EnableRateLimiting("login")]
        public IActionResult AdminLogin(AdminLoginDto dto)
        {
            var expected = _config["PlatformAdmin:Password"];

            if (string.IsNullOrEmpty(expected) || !CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(dto.Password), Encoding.UTF8.GetBytes(expected)))
                return Unauthorized(new { Success = false, Message = "Invalid credentials" });

            return Ok(new { Success = true, Message = "Login successful", Data = _jwtHelper.GenerateAdminToken() });
        }

        [HttpPost("login")]
        [EnableRateLimiting("login")]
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
