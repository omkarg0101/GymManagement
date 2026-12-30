using GymManagementSystem.DTOs;
using GymManagementSystem.Entities;
using GymManagementSystem.Helpers;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Services
{
    public class AuthService
    {
        private readonly ApplicationDbContext _context;

        private readonly JwtHelper _jwtHelper;

        public AuthService(ApplicationDbContext context, JwtHelper jwtHelper)
        {
            _context = context;
            _jwtHelper = jwtHelper;
        }

        public async Task<string?> LoginAsync(LoginDto dto)
        {
            var user = await _context.GymUsers
                .Include(u => u.GymTenant)
                .FirstOrDefaultAsync(u => u.GymTenant.GymShortName == dto.GymShortName
                    && u.Username == dto.Username && u.IsActive && u.GymTenant.IsActive);

            if (user == null || !Passwords.Verify(dto.Password, user.PasswordHash))
                return null;

            return _jwtHelper.GenerateToken(user, user.GymTenant.GymShortName);
        }

        public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            var user = await _context.GymUsers.FindAsync(userId);

            if (user == null || !Passwords.Verify(dto.CurrentPassword, user.PasswordHash))
                return false;

            user.PasswordHash = Passwords.Hash(dto.NewPassword);
            user.TokenVersion++;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
