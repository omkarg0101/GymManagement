using GymManagementSystem.Entities;
using GymManagementSystem.DTOs;
using GymManagementSystem.Rules;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Services
{
    public class PaymentService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PaymentService> _logger;
        private readonly GymCalendar _calendar;

        public PaymentService(ApplicationDbContext context, ILogger<PaymentService> logger, GymCalendar calendar)
        {
            _context = context;
            _logger = logger;
            _calendar = calendar;
        }

        // shortcut: reads every active member's memberships; aggregate in SQL once a gym has thousands.
        public async Task<PaymentSummary> GetSummaryAsync()
        {
            var today = _calendar.Today;
            var monthStart = _calendar.MonthStartUtc;

            var collected = await _context.Payments
                .Where(p => p.PaymentDate >= monthStart)
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            var members = await _context.Members.AsNoTracking()
                .Where(m => m.IsActive)
                .Include(m => m.MemberSubscriptions).ThenInclude(s => s.MembershipPlan)
                .Include(m => m.MemberSubscriptions).ThenInclude(s => s.Payments)
                .ToListAsync();

            var overdue = new List<OverdueItem>();
            foreach (var member in members)
            {
                foreach (var s in member.MemberSubscriptions)
                {
                    var balance = s.TotalAmount - s.AmountPaid;
                    if (Dues.BalanceDaysLate(s.SubscriptionStartDate, balance, today) is { } late)
                        overdue.Add(new(member.Id, member.FullName, member.Mobile, s.Id,
                            s.MembershipPlanId, s.MembershipPlan.Name, balance, late));
                }

                var last = member.MemberSubscriptions.MaxBy(s => s.SubscriptionEndDate);
                if (last is not null && Dues.RenewalDaysLate(last.SubscriptionEndDate, today) is { } lapsed)
                {
                    var plan = last.MembershipPlan;
                    overdue.Add(new(member.Id, member.FullName, member.Mobile, null,
                        plan.IsActive ? plan.Id : 0, plan.Name, plan.IsActive ? plan.Price : last.Price, lapsed));
                }
            }

            return new(collected, overdue.Sum(o => o.Amount), overdue.Select(o => o.MemberId).Distinct().Count(),
                overdue.OrderByDescending(o => o.DaysLate).ThenBy(o => o.FullName).ToList());
        }

        private static IQueryable<Payment> WithNames(IQueryable<Payment> query)
            => query.Include(p => p.MemberSubscription.Member)
                    .Include(p => p.MemberSubscription.MembershipPlan);

        public async Task<(IEnumerable<Payment> Items, int Total)> GetAllAsync(int page, int pageSize)
        {
            var query = _context.Payments.AsNoTracking();

            var total = await query.CountAsync();
            var items = await WithNames(query)
                .OrderByDescending(p => p.PaymentDate).ThenByDescending(p => p.Id)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task<Payment?> GetByIdAsync(int id)
            => await WithNames(_context.Payments)
                   .AsNoTracking()
                   .FirstOrDefaultAsync(p => p.Id == id);

        public async Task<IEnumerable<Payment>> GetByMemberIdAsync(int memberId)
            => await WithNames(_context.Payments)
                   .AsNoTracking()
                   .Where(p => p.MemberSubscription.MemberId == memberId)
                   .OrderByDescending(p => p.PaymentDate)
                   .ToListAsync();

        public async Task<Payment> AddAsync(PaymentRequest request)
        {
            await EnsureWithinTotalAsync(request.MemberSubscriptionId, request.Amount, 0);

            var payment = new Payment
            {
                MemberSubscriptionId = request.MemberSubscriptionId,
                Amount = request.Amount,
                PaymentMode = request.PaymentMode,
                Notes = request.Notes,
                PaymentDate = request.PaymentDate == default ? DateTime.UtcNow : request.PaymentDate
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
            await _context.Entry(payment).Reference(p => p.MemberSubscription).Query()
                .Include(m => m.Member).Include(m => m.MembershipPlan).LoadAsync();

            _logger.LogInformation("Created payment {PaymentId} for membership {MemberSubscriptionId}",
                payment.Id, payment.MemberSubscriptionId);

            return payment;
        }

        public async Task<Payment?> UpdateAsync(int id, PaymentRequest payment)
        {
            var existing = await WithNames(_context.Payments).FirstOrDefaultAsync(p => p.Id == id);

            if (existing is null)
            {
                _logger.LogWarning("Update failed — payment {PaymentId} not found", id);
                return null;
            }

            await EnsureWithinTotalAsync(existing.MemberSubscriptionId, payment.Amount, id);

            existing.Amount = payment.Amount;
            existing.PaymentMode = payment.PaymentMode;
            existing.Notes = payment.Notes;
            if (payment.PaymentDate != default)
                existing.PaymentDate = payment.PaymentDate;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated payment {PaymentId}", id);

            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var payment = await _context.Payments.FirstOrDefaultAsync(p => p.Id == id);

            if (payment is null)
            {
                _logger.LogWarning("Delete failed — payment {PaymentId} not found", id);
                return false;
            }

            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deleted payment {PaymentId}", id);

            return true;
        }

        // shortcut: two simultaneous payments can both pass; use a serializable transaction if counters share members.
        private async Task EnsureWithinTotalAsync(int subscriptionId, decimal amount, int ownPaymentId)
        {
            if (amount <= 0)
                throw new RuleException("Payment amount must be greater than zero.");

            var subscription = await _context.MemberSubscriptions
                .AsNoTracking()
                .Include(s => s.Payments)
                .FirstOrDefaultAsync(s => s.Id == subscriptionId)
                ?? throw new RuleException($"Membership with Id '{subscriptionId}' does not exist.");

            var others = subscription.Payments.Where(p => p.Id != ownPaymentId).Sum(p => p.Amount);
            MembershipTerms.EnsurePaidWithinTotal(subscription.TotalAmount, others + amount);
        }
    }
}
