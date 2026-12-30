using GymManagementSystem.DTOs;
using GymManagementSystem.Entities;
using GymManagementSystem.Helpers;
using GymManagementSystem.Rules;
using Microsoft.EntityFrameworkCore;
using System;

namespace GymManagementSystem.Services
{
    public class GymTenantService
    {
        private readonly ApplicationDbContext _context;

        public GymTenantService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GymTenant>> GetAllAsync()
            => await WithOwnersAsync(await _context.GymTenants.AsNoTracking().ToListAsync());

        public async Task<GymTenant?> GetByIdAsync(int id)
            => (await WithOwnersAsync(await _context.GymTenants.AsNoTracking()
                   .Where(x => x.Id == id).ToListAsync())).FirstOrDefault();

        public async Task<IEnumerable<GymTenant>> GetActiveTenantsAsync()
            => await WithOwnersAsync(await _context.GymTenants.AsNoTracking()
                   .Where(x => x.IsActive).ToListAsync());

        private async Task<List<GymTenant>> WithOwnersAsync(List<GymTenant> gyms)
        {
            var ids = gyms.Select(g => g.Id).ToList();
            var owners = await _context.GymUsers.AsNoTracking()
                .Where(u => u.Role == Roles.Owner && ids.Contains(u.GymTenantId))
                .ToListAsync();

            foreach (var gym in gyms)
                gym.OwnerUsername = owners.FirstOrDefault(u => u.GymTenantId == gym.Id)?.Username;

            return gyms;
        }

        public async Task<GymTenant> CreateAsync(GymTenantDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Password))
                throw new RuleException("Password is required.");

            await EnsureShortNameFreeAsync(dto.GymShortName, 0);

            var entity = new GymTenant { CreatedDate = DateTime.UtcNow, OwnerUsername = dto.Username };
            Apply(entity, dto);

            _context.GymUsers.Add(new GymUser
            {
                GymTenant = entity,
                Username = dto.Username,
                PasswordHash = Passwords.Hash(dto.Password),
                Role = Roles.Owner,
                CreatedDate = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<GymTenant?> UpdateAsync(int id, GymTenantDto dto)
        {
            var existing = await _context.GymTenants.FindAsync(id);
            if (existing is null) return null;

            await EnsureShortNameFreeAsync(dto.GymShortName, id);

            Apply(existing, dto);
            existing.ModifyDate = DateTime.UtcNow;

            var owner = await _context.GymUsers
                .FirstOrDefaultAsync(u => u.GymTenantId == id && u.Role == Roles.Owner);
            if (owner is null)
            {
                await _context.SaveChangesAsync();
                return existing;
            }

            if (await _context.GymUsers.AnyAsync(u => u.GymTenantId == id && u.Id != owner.Id && u.Username == dto.Username))
                throw new RuleException("Username already exists.");

            owner.Username = dto.Username;
            existing.OwnerUsername = dto.Username;
            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                owner.PasswordHash = Passwords.Hash(dto.Password);
                owner.TokenVersion++;
            }

            await _context.SaveChangesAsync();
            return existing;
        }

        // Deactivates only: members and payment history must survive.
        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.GymTenants.FindAsync(id);
            if (entity is null) return false;

            entity.IsActive = false;
            entity.ModifyDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task EnsureShortNameFreeAsync(string shortName, int ownId)
        {
            if (await _context.GymTenants.AnyAsync(x => x.GymShortName == shortName && x.Id != ownId))
                throw new RuleException("GymShortName already exists.");
        }

        private static void Apply(GymTenant entity, GymTenantDto dto)
        {
            entity.GymName = dto.GymName;
            entity.GymShortName = dto.GymShortName;
            entity.Address = dto.Address;
            entity.Mobile = dto.Mobile;
            entity.Email = dto.Email;
            entity.IsActive = dto.IsActive;
        }
    }
}
