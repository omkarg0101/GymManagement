using GymManagementSystem.Entities;
using GymManagementSystem.Interface;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Services
{
    public class GymTenantsSubscriptionService : IGymTenantsSubscriptionService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<GymTenantsSubscriptionService> _logger;

        public GymTenantsSubscriptionService(
            ApplicationDbContext context,
            ILogger<GymTenantsSubscriptionService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<GymTenantsSubscription>> GetAllAsync(int gymTenantId)
            => await _context.GymTenantsSubscriptions
                   .AsNoTracking()
                   .Where(s => s.GymTenantId == gymTenantId)
                   .OrderByDescending(s => s.SubscriptionStartDate)
                   .ToListAsync();

        public async Task<GymTenantsSubscription?> GetByIdAsync(int id)
            => await _context.GymTenantsSubscriptions
                   .AsNoTracking()
                   .FirstOrDefaultAsync(s => s.Id == id);

        public async Task<GymTenantsSubscription?> GetActiveSubscriptionAsync(int gymTenantId)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            return await _context.GymTenantsSubscriptions
                .AsNoTracking()
                .Where(s => s.GymTenantId == gymTenantId
                         && s.SubscriptionStartDate <= today
                         && s.SubscriptionEndDate >= today)
                .OrderByDescending(s => s.SubscriptionEndDate)
                .FirstOrDefaultAsync();
        }

        public async Task<GymTenantsSubscription> AddAsync(GymTenantsSubscription subscription)
        {
            // Check gym exists
            var gym = await _context.GymTenants
                .FindAsync(subscription.GymTenantId);

            if (gym is null)
                throw new InvalidOperationException(
                    $"GymTenant with Id '{subscription.GymTenantId}' does not exist.");

            // Validate dates
            if (subscription.SubscriptionEndDate <= subscription.SubscriptionStartDate)
                throw new InvalidOperationException(
                    "SubscriptionEndDate must be greater than SubscriptionStartDate.");

            // Validate amount
            if (subscription.AmountPaid < 0 || subscription.PendingAmount < 0)
                throw new InvalidOperationException(
                    "AmountPaid and PendingAmount cannot be negative.");

            subscription.CreatedDate = DateTime.UtcNow;
            subscription.ModifyDate = null;

            _context.GymTenantsSubscriptions.Add(subscription);

            // Activate gym and update subscription end date
            gym.IsActive = true;
            gym.SubscriptionEndDate = subscription.SubscriptionEndDate
                .ToDateTime(TimeOnly.MinValue);
            gym.ModifyDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Subscription {SubId} added for GymTenant {GymId}. Gym activated till {EndDate}",
                subscription.Id, subscription.GymTenantId, subscription.SubscriptionEndDate);

            return subscription;
        }

        public async Task<GymTenantsSubscription?> UpdateAsync(int id, GymTenantsSubscription subscription)
        {
            var existing = await _context.GymTenantsSubscriptions.FindAsync(id);

            if (existing is null)
            {
                _logger.LogWarning("Update failed — subscription {SubId} not found", id);
                return null;
            }

            // Validate dates
            if (subscription.SubscriptionEndDate <= subscription.SubscriptionStartDate)
                throw new InvalidOperationException(
                    "SubscriptionEndDate must be greater than SubscriptionStartDate.");

            // Validate amount
            if (subscription.AmountPaid < 0 || subscription.PendingAmount < 0)
                throw new InvalidOperationException(
                    "AmountPaid and PendingAmount cannot be negative.");

            existing.SubscriptionStartDate = subscription.SubscriptionStartDate;
            existing.SubscriptionEndDate = subscription.SubscriptionEndDate;
            existing.AmountPaid = subscription.AmountPaid;
            existing.PendingAmount = subscription.PendingAmount;
            existing.ModifyDate = DateTime.UtcNow;

            // Update gym subscription end date
            var gym = await _context.GymTenants.FindAsync(existing.GymTenantId);
            if (gym is not null)
            {
                gym.SubscriptionEndDate = subscription.SubscriptionEndDate
                    .ToDateTime(TimeOnly.MinValue);
                gym.ModifyDate = DateTime.UtcNow;

                // Reactivate if end date is in future
                var today = DateOnly.FromDateTime(DateTime.UtcNow);
                gym.IsActive = subscription.SubscriptionEndDate >= today;
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated subscription {SubId}", id);

            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var subscription = await _context.GymTenantsSubscriptions.FindAsync(id);

            if (subscription is null)
            {
                _logger.LogWarning("Delete failed — subscription {SubId} not found", id);
                return false;
            }

            _context.GymTenantsSubscriptions.Remove(subscription);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deleted subscription {SubId}", id);

            return true;
        }
    }
}
