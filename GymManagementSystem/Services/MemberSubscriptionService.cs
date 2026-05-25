using GymManagementSystem.Entities;
using GymManagementSystem.Interface;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Services
{
    public class MemberSubscriptionService : IMemberSubscriptionService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MemberSubscriptionService> _logger;

        public MemberSubscriptionService(
            ApplicationDbContext context,
            ILogger<MemberSubscriptionService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<MemberSubscription>> GetAllAsync(int gymTenantId)
            => await _context.MemberSubscriptions
                   .AsNoTracking()
                   .Where(s => s.Member.GymTenantId == gymTenantId)
                   .OrderByDescending(s => s.SubscriptionStartDate)
                   .ToListAsync();

        public async Task<MemberSubscription?> GetByIdAsync(int id)
            => await _context.MemberSubscriptions
                   .AsNoTracking()
                   .FirstOrDefaultAsync(s => s.Id == id);

        public async Task<MemberSubscription?> GetActiveSubscriptionAsync(int memberId)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            return await _context.MemberSubscriptions
                .AsNoTracking()
                .Where(s => s.MemberId == memberId
                         && s.SubscriptionStartDate <= today
                         && s.SubscriptionEndDate >= today)
                .OrderByDescending(s => s.SubscriptionEndDate)
                .FirstOrDefaultAsync();
        }

        public async Task<MemberSubscription> AddAsync(MemberSubscription subscription)
        {
            // Check member exists
            var member = await _context.Members
                .FindAsync(subscription.MemberId);

            if (member is null)
                throw new InvalidOperationException(
                    $"Member with Id '{subscription.MemberId}' does not exist.");

            // Validate dates
            if (subscription.SubscriptionEndDate <= subscription.SubscriptionStartDate)
                throw new InvalidOperationException(
                    "SubscriptionEndDate must be greater than SubscriptionStartDate.");

            // Validate amounts
            if (subscription.AmountPaid < 0 || subscription.PendingAmount < 0)
                throw new InvalidOperationException(
                    "AmountPaid and PendingAmount cannot be negative.");

            subscription.CreatedDate = DateTime.UtcNow;
            subscription.ModifyDate = null;

            _context.MemberSubscriptions.Add(subscription);

            // ✅ Update Member table
            member.SubscriptionEndDate = subscription.SubscriptionEndDate
                .ToDateTime(TimeOnly.MinValue);
            member.IsActive = true;
            member.ModifyDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Subscription {SubId} added for Member {MemberId}. Active till {EndDate}",
                subscription.Id, subscription.MemberId, subscription.SubscriptionEndDate);

            return subscription;
        }

        public async Task<MemberSubscription?> UpdateAsync(int id, MemberSubscription subscription)
        {
            var existing = await _context.MemberSubscriptions.FindAsync(id);

            if (existing is null)
            {
                _logger.LogWarning("Update failed — subscription {SubId} not found", id);
                return null;
            }

            // Validate dates
            if (subscription.SubscriptionEndDate <= subscription.SubscriptionStartDate)
                throw new InvalidOperationException(
                    "SubscriptionEndDate must be greater than SubscriptionStartDate.");

            // Validate amounts
            if (subscription.AmountPaid < 0 || subscription.PendingAmount < 0)
                throw new InvalidOperationException(
                    "AmountPaid and PendingAmount cannot be negative.");

            existing.SubscriptionStartDate = subscription.SubscriptionStartDate;
            existing.SubscriptionEndDate = subscription.SubscriptionEndDate;
            existing.AmountPaid = subscription.AmountPaid;
            existing.PendingAmount = subscription.PendingAmount;
            existing.ModifyDate = DateTime.UtcNow;

            // ✅ Update Member table
            var member = await _context.Members.FindAsync(existing.MemberId);
            if (member is not null)
            {
                member.SubscriptionEndDate = subscription.SubscriptionEndDate
                    .ToDateTime(TimeOnly.MinValue);
                member.ModifyDate = DateTime.UtcNow;

                // Reactivate if end date is in future
                var today = DateOnly.FromDateTime(DateTime.UtcNow);
                member.IsActive = subscription.SubscriptionEndDate >= today;
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated subscription {SubId}", id);

            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var subscription = await _context.MemberSubscriptions.FindAsync(id);

            if (subscription is null)
            {
                _logger.LogWarning("Delete failed — subscription {SubId} not found", id);
                return false;
            }

            _context.MemberSubscriptions.Remove(subscription);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deleted subscription {SubId}", id);

            return true;
        }
    }
}
