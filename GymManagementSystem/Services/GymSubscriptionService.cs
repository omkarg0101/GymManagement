using GymManagementSystem.Entities;
using GymManagementSystem.DTOs;
using GymManagementSystem.Rules;
using Microsoft.EntityFrameworkCore;
using System;

namespace GymManagementSystem.Services
{
    public class GymSubscriptionService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<GymSubscriptionService> _logger;

        private readonly GymCalendar _calendar;

        public GymSubscriptionService(ApplicationDbContext context, ILogger<GymSubscriptionService> logger, GymCalendar calendar)
        {
            _context = context;
            _logger = logger;
            _calendar = calendar;
        }

        public async Task<IEnumerable<GymSubscription>> GetAllAsync(int? gymTenantId = null)
            => await _context.GymSubscriptions
                   .AsNoTracking()
                   .Include(s => s.GymTenant)
                   .Where(s => gymTenantId == null || s.GymTenantId == gymTenantId)
                   .OrderByDescending(s => s.SubscriptionStartDate)
                   .ToListAsync();

        public async Task<GymSubscription?> GetByIdAsync(int id)
            => await _context.GymSubscriptions
                   .AsNoTracking()
                   .Include(s => s.GymTenant)
                   .FirstOrDefaultAsync(s => s.Id == id);

        public async Task<GymSubscription?> GetActiveSubscriptionAsync(int gymTenantId)
            => await _context.GymSubscriptions
                   .AsNoTracking()
                   .Include(s => s.GymTenant)
                   .Running(gymTenantId, _calendar.Today)
                   .FirstOrDefaultAsync();

        public async Task<GymSubscription> AddAsync(GymSubscriptionRequest request)
        {
            var subscription = new GymSubscription { GymTenantId = request.GymTenantId, CreatedDate = DateTime.UtcNow };
            Apply(subscription, request);

            bool gymExists = await _context.GymTenants
                .AnyAsync(x => x.Id == subscription.GymTenantId);

            if (!gymExists)
                throw new RuleException(
                    $"GymTenant with Id '{subscription.GymTenantId}' does not exist.");

            if (subscription.SubscriptionEndDate <= subscription.SubscriptionStartDate)
                throw new RuleException(
                    "SubscriptionEndDate must be greater than SubscriptionStartDate.");

            _context.GymSubscriptions.Add(subscription);
            await _context.SaveChangesAsync();
            await _context.Entry(subscription).Reference(s => s.GymTenant).LoadAsync();

            _logger.LogInformation("Created subscription {SubscriptionId} for tenant {TenantId}",
                subscription.Id, subscription.GymTenantId);

            return subscription;
        }

        public async Task<GymSubscription?> UpdateAsync(int id, GymSubscriptionRequest subscription)
        {
            var existing = await _context.GymSubscriptions.FindAsync(id);

            if (existing is null)
            {
                _logger.LogWarning("Update failed — subscription {SubscriptionId} not found", id);
                return null;
            }

            if (subscription.SubscriptionEndDate <= subscription.SubscriptionStartDate)
                throw new RuleException(
                    "SubscriptionEndDate must be greater than SubscriptionStartDate.");

            Apply(existing, subscription);

            await _context.SaveChangesAsync();
            await _context.Entry(existing).Reference(s => s.GymTenant).LoadAsync();

            _logger.LogInformation("Updated subscription {SubscriptionId}", id);

            return existing;
        }

        private static void Apply(GymSubscription entity, GymSubscriptionRequest request)
        {
            entity.SubscriptionStartDate = request.SubscriptionStartDate;
            entity.SubscriptionEndDate = request.SubscriptionEndDate;
            entity.PlanType = request.PlanType;
            entity.TotalAmount = request.TotalAmount;
            entity.TotalAmountPaid = request.TotalAmountPaid;
            entity.IsActive = request.IsActive;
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
