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

        public async Task<string?> LoginAsync(LoginDto dto)
        {
            var gym = await _context.GymTenants
                .FirstOrDefaultAsync(x =>
                    x.GymShortName == dto.GymShortName);

            if (gym == null)
                return null;

            var user = await _context.GymTenants
                .FirstOrDefaultAsync(x =>
                    x.Username == dto.Username &&
                    x.Password == dto.Password);

            if (user == null)
                return null;

            return _jwtHelper.GenerateToken(user);
        }
    }
}
