using GymManagementSystem.Entities;
using GymManagementSystem.Interface;
using Microsoft.EntityFrameworkCore;
using System;

namespace GymManagementSystem.Services
{
    public class GymSubscriptionService : IGymSubscriptionService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<GymSubscriptionService> _logger;

        public GymSubscriptionService(ApplicationDbContext context, ILogger<GymSubscriptionService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<GymSubscription>> GetAllAsync()
            => await _context.GymSubscriptions
                   .AsNoTracking()
                   .OrderByDescending(s => s.SubscriptionStartDate)
                   .ToListAsync();

        public async Task<GymSubscription?> GetByIdAsync(int id)
            => await _context.GymSubscriptions
                   .AsNoTracking()
                   .FirstOrDefaultAsync(s => s.Id == id);

        public async Task<GymSubscription?> GetActiveSubscriptionAsync(int gymTenantId)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            return await _context.GymSubscriptions
                .AsNoTracking()
                .Where(s => s.GymTenantId == gymTenantId
                         && s.IsActive
                         && s.SubscriptionStartDate <= today
                         && s.SubscriptionEndDate >= today)
                .FirstOrDefaultAsync();
        }

        public async Task<GymSubscription> AddAsync(GymSubscription subscription)
        {
            bool gymExists = await _context.GymTenants
                .AnyAsync(x => x.Id == subscription.GymTenantId);

            if (!gymExists)
                throw new InvalidOperationException(
                    $"GymTenant with Id '{subscription.GymTenantId}' does not exist.");

            if (subscription.SubscriptionEndDate <= subscription.SubscriptionStartDate)
                throw new InvalidOperationException(
                    "SubscriptionEndDate must be greater than SubscriptionStartDate.");

            subscription.CreatedDate = DateTime.UtcNow;

            _context.GymSubscriptions.Add(subscription);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created subscription {SubscriptionId} for tenant {TenantId}",
                subscription.Id, subscription.GymTenantId);

            return subscription;
        }

        public async Task<GymSubscription?> UpdateAsync(int id, GymSubscription subscription)
        {
            var existing = await _context.GymSubscriptions.FindAsync(id);

            if (existing is null)
            {
                _logger.LogWarning("Update failed — subscription {SubscriptionId} not found", id);
                return null;
            }

            if (subscription.SubscriptionEndDate <= subscription.SubscriptionStartDate)
                throw new InvalidOperationException(
                    "SubscriptionEndDate must be greater than SubscriptionStartDate.");

            existing.SubscriptionStartDate = subscription.SubscriptionStartDate;
            existing.SubscriptionEndDate = subscription.SubscriptionEndDate;
            existing.PlanType = subscription.PlanType;
            existing.TotalAmountPaid = subscription.TotalAmountPaid;
            existing.IsActive = subscription.IsActive;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated subscription {SubscriptionId}", id);

            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var subscription = await _context.GymSubscriptions
                .FirstOrDefaultAsync(s => s.Id == id );

            if (subscription is null)
            {
                _logger.LogWarning("Delete failed — subscription {SubscriptionId} not found", id);
                return false;
            }

            _context.GymSubscriptions.Remove(subscription);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deleted subscription {SubscriptionId}", id);

            return true;
        }
    }
}
