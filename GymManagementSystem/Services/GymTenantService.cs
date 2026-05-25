using GymManagementSystem.Entities;
using GymManagementSystem.Interface;
using Microsoft.EntityFrameworkCore;
using System;

namespace GymManagementSystem.Services
{
    public class GymTenantService : IGymTenantService
    {
        private readonly ApplicationDbContext _context;

        public GymTenantService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GymTenant>> GetAllAsync()
            => await _context.GymTenants.AsNoTracking().ToListAsync();

        public async Task<GymTenant?> GetByIdAsync(int id)
            => await _context.GymTenants.AsNoTracking()
                   .FirstOrDefaultAsync(x => x.Id == id);

        public async Task<IEnumerable<GymTenant>> GetActiveTenantsAsync()
            => await _context.GymTenants.AsNoTracking()
                   .Where(x => x.IsActive).ToListAsync();

        public async Task<GymTenant> CreateAsync(GymTenant entity)
        {
            bool shortNameExists = await _context.GymTenants
                .AnyAsync(x => x.GymShortName == entity.GymShortName && x.GymName == entity.GymName && x.Username == entity.Username);

            if (shortNameExists)
                throw new InvalidOperationException(
                    $"GymName Or GymShortName Or Username already exists.");

            //if (entity.SubscriptionEndDate.HasValue && entity.SubscriptionEndDate.Value <= DateTime.UtcNow)
            //    throw new InvalidOperationException(
            //        "Subscription EndDate must be a future date.");

            entity.CreatedDate = DateTime.UtcNow;
            entity.SubscriptionEndDate = null;
            entity.ModifyDate = null;

            _context.GymTenants.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<GymTenant?> UpdateAsync(int id, GymTenant entity)
        {
            var existing = await _context.GymTenants.FindAsync(id);
            if (existing is null) return null;

            bool shortNameTaken = await _context.GymTenants
                .AnyAsync(x => x.GymShortName == entity.GymShortName && x.Id != id && x.GymName == entity.GymName && x.Username == entity.Username);

            if (shortNameTaken)
                throw new InvalidOperationException(
                    $"GymName Or GymShortName Or Username is already taken.");

            //if (entity.SubscriptionEndDate.HasValue && entity.SubscriptionEndDate.Value <= entity.CreatedDate)
            //    throw new InvalidOperationException(
            //        "Subscription EndDate must be a future date.");

            existing.GymName = entity.GymName;
            existing.GymShortName = entity.GymShortName;
            existing.Address = entity.Address;
            existing.IsActive = entity.IsActive;
            existing.SubscriptionEndDate = entity.SubscriptionEndDate;
            existing.ModifyDate = DateTime.UtcNow;
            existing.Username = entity.Username;

            if(!string.IsNullOrWhiteSpace(entity.Password) && entity.Password != existing.Password)
                existing.Password = entity.Password;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.GymTenants.FindAsync(id);
            if (entity is null) return false;

            _context.GymTenants.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
