using GymManagementSystem.DTOs;
using GymManagementSystem.Entities;
using GymManagementSystem.Helpers;
using GymManagementSystem.Interface;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;

        private readonly JwtHelper _jwtHelper;

        public AuthService(ApplicationDbContext context,JwtHelper jwtHelper)
        {
            _context = context;
            _jwtHelper = jwtHelper;
        }

        public async Task<LoginResultDto?> LoginAsync(LoginDto dto)
        {
            var gym = await _context.GymTenants
                .FirstOrDefaultAsync(x =>
                    x.GymShortName == dto.GymShortName && x.Username ==dto.Username && x.Password == dto.Password);

            if (gym == null)
                return new LoginResultDto
                {
                    Success = false,
                    Message = "Invalid credentials"
                };

            // Check if subscription has expired — auto deactivate
            if (gym.SubscriptionEndDate.HasValue &&
                gym.SubscriptionEndDate.Value < DateTime.UtcNow)
            {
                if (gym.IsActive)
                {
                    gym.IsActive = false;
                    await _context.SaveChangesAsync();
                }

                return new LoginResultDto
                {
                    Success = false,
                    Message = "Your subscription has expired. Please add a subscription to activate your account."
                };
            }

            // Check if manually deactivated
            if (!gym.IsActive)
                return new LoginResultDto
                {
                    Success = false,
                    Message = "Your account is inactive. Please add a subscription to activate your account."
                };

            return new LoginResultDto
            {
                Success = true,
                Message = "Login successful",
                Token = _jwtHelper.GenerateToken(gym)
            };
        }
    }
}
