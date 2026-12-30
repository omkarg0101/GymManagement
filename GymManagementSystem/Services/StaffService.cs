using GymManagementSystem.DTOs;
using GymManagementSystem.Entities;
using GymManagementSystem.Helpers;
using GymManagementSystem.Rules;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Services
{
    public class StaffService
    {
        private readonly ApplicationDbContext _context;

        public StaffService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GymUser>> GetAllAsync(int gymTenantId)
            => await _context.GymUsers.AsNoTracking()
                   .Where(u => u.GymTenantId == gymTenantId && u.Role == Roles.Staff)
                   .OrderBy(u => u.Username)
                   .ToListAsync();

        public async Task<GymUser> AddAsync(StaffDto dto, int gymTenantId)
        {
            if (string.IsNullOrWhiteSpace(dto.Password))
                throw new RuleException("Password is required.");

            await EnsureUsernameFreeAsync(gymTenantId, dto.Username, 0);

            var user = new GymUser
            {
                GymTenantId = gymTenantId,
                Username = dto.Username,
                PasswordHash = Passwords.Hash(dto.Password),
                Role = Roles.Staff,
                IsActive = dto.IsActive,
                CreatedDate = DateTime.UtcNow
            };

            _context.GymUsers.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<GymUser?> UpdateAsync(int id, StaffDto dto, int gymTenantId)
        {
            var user = await _context.GymUsers.FirstOrDefaultAsync(
                u => u.Id == id && u.GymTenantId == gymTenantId && u.Role == Roles.Staff);
            if (user is null) return null;

            await EnsureUsernameFreeAsync(gymTenantId, dto.Username, id);

            if (!string.IsNullOrWhiteSpace(dto.Password))
                user.PasswordHash = Passwords.Hash(dto.Password);

            if (!string.IsNullOrWhiteSpace(dto.Password) || !dto.IsActive)
                user.TokenVersion++;

            user.Username = dto.Username;
            user.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
            return user;
        }

        private async Task EnsureUsernameFreeAsync(int gymTenantId, string username, int ownId)
        {
            if (await _context.GymUsers.AnyAsync(u => u.GymTenantId == gymTenantId && u.Username == username && u.Id != ownId))
                throw new RuleException("Username already exists.");
        }
    }
}
