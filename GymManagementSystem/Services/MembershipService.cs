using GymManagementSystem.DTOs;
using GymManagementSystem.Entities;
using GymManagementSystem.Rules;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Services
{
    public class MembershipService
    {
        private readonly ApplicationDbContext _context;
        private readonly GymCalendar _calendar;

        public MembershipService(ApplicationDbContext context, GymCalendar calendar)
        {
            _context = context;
            _calendar = calendar;
        }

        public async Task<IEnumerable<MembershipPlan>> GetPlansAsync()
            => await _context.MembershipPlans.AsNoTracking().OrderBy(p => p.DurationMonths).ToListAsync();

        public async Task<MembershipPlan> AddPlanAsync(MembershipPlanRequest request)
        {
            await EnsureNameFreeAsync(request.Name, 0);

            var plan = new MembershipPlan { GymTenantId = _context.CurrentGymId, CreatedDate = DateTime.UtcNow };
            Apply(plan, request);

            _context.MembershipPlans.Add(plan);
            await _context.SaveChangesAsync();
            return plan;
        }

        // Plans are never deleted; set IsActive = false to stop selling one.
        public async Task<MembershipPlan?> UpdatePlanAsync(int id, MembershipPlanRequest request)
        {
            var existing = await _context.MembershipPlans.FirstOrDefaultAsync(p => p.Id == id);
            if (existing is null) return null;

            await EnsureNameFreeAsync(request.Name, id);
            Apply(existing, request);

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<IEnumerable<MemberSubscription>> GetByMemberAsync(int memberId)
            => await _context.MemberSubscriptions.AsNoTracking()
                   .Include(s => s.Payments)
                   .Include(s => s.Member)
                   .Include(s => s.MembershipPlan)
                   .Where(s => s.MemberId == memberId)
                   .OrderByDescending(s => s.SubscriptionStartDate)
                   .ToListAsync();

        public async Task<MemberSubscription> SubscribeAsync(MemberSubscriptionDto dto, bool isOwner)
        {
            var member = await _context.Members.FirstOrDefaultAsync(m => m.Id == dto.MemberId && m.IsActive)
                ?? throw new RuleException("Active member not found.");

            var plan = await _context.MembershipPlans
                .FirstOrDefaultAsync(p => p.Id == dto.MembershipPlanId && p.IsActive)
                ?? throw new RuleException("Active plan not found.");

            var lastEnd = await _context.MemberSubscriptions
                .Where(s => s.MemberId == member.Id)
                .MaxAsync(s => (DateOnly?)s.SubscriptionEndDate);

            var isFirst = lastEnd is null;
            var fee = MembershipTerms.JoiningFee(isFirst, dto.JoiningFee);
            MembershipTerms.EnsureMayCharge(isOwner, isFirst, fee, plan.JoiningFee);

            var start = MembershipTerms.Start(dto.StartDate, _calendar.Today, lastEnd);
            var end = MembershipTerms.End(start, plan.DurationMonths);
            await EnsureNoOverlapAsync(member.Id, start, end, 0);

            var subscription = new MemberSubscription
            {
                Member = member,
                MembershipPlan = plan,
                Price = plan.Price,
                JoiningFee = fee,
                SubscriptionStartDate = start,
                SubscriptionEndDate = end,
                CreatedDate = DateTime.UtcNow
            };

            _context.MemberSubscriptions.Add(subscription);
            await _context.SaveChangesAsync();
            return subscription;
        }

        public async Task<MemberSubscription?> UpdateAsync(int id, MemberSubscriptionUpdateDto dto)
        {
            var subscription = await _context.MemberSubscriptions
                .Include(s => s.Payments)
                .Include(s => s.Member)
                .Include(s => s.MembershipPlan)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (subscription is null) return null;

            var plan = await _context.MembershipPlans.FirstOrDefaultAsync(p => p.Id == dto.MembershipPlanId)
                ?? throw new RuleException("Plan not found.");
            var planChanged = plan.Id != subscription.MembershipPlanId;
            if (planChanged && !plan.IsActive)
                throw new RuleException("Active plan not found.");

            var oldStart = subscription.SubscriptionStartDate;
            var start = dto.StartDate ?? oldStart;
            var end = subscription.SubscriptionEndDate;
            if (planChanged || start != oldStart)
            {
                // Frozen days are on top of the term, so they survive the change.
                end = MembershipTerms.End(start, planChanged ? plan.DurationMonths
                        : MembershipTerms.Months(oldStart, end.AddDays(-subscription.FrozenDays)))
                    .AddDays(subscription.FrozenDays);
                await EnsureNoOverlapAsync(subscription.MemberId, start, end, id);
            }

            var isFirst = !await _context.MemberSubscriptions
                .AnyAsync(s => s.MemberId == subscription.MemberId && s.Id < id);
            var fee = MembershipTerms.JoiningFee(isFirst,
                dto.JoiningFee ?? (isFirst ? subscription.JoiningFee : null));
            // Same plan keeps the price it was sold at.
            var price = planChanged ? plan.Price : subscription.Price;
            MembershipTerms.EnsurePaidWithinTotal(price + fee, subscription.AmountPaid);

            subscription.MembershipPlan = plan;
            subscription.MembershipPlanId = plan.Id;
            subscription.SubscriptionStartDate = start;
            subscription.SubscriptionEndDate = end;
            subscription.Price = price;
            subscription.JoiningFee = fee;
            subscription.ModifyDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return subscription;
        }

        public async Task<MemberSubscription?> FreezeAsync(int id, DateOnly from, int days)
        {
            var subscription = await ForFreezeAsync(id);
            if (subscription is null) return null;

            Freeze.EnsureValid(subscription.SubscriptionStartDate, subscription.SubscriptionEndDate,
                subscription.FrozenTo, from, days);

            await MoveEndAsync(subscription, days);
            subscription.FrozenFrom = from;
            subscription.FrozenTo = from.AddDays(days - 1);

            await _context.SaveChangesAsync();
            return subscription;
        }

        public async Task<MemberSubscription?> EndFreezeAsync(int id)
        {
            var subscription = await ForFreezeAsync(id);
            if (subscription is null) return null;

            var today = _calendar.Today;
            var unused = subscription is { FrozenFrom: { } from, FrozenTo: { } to }
                ? Freeze.Unused(from, to, today) : 0;
            if (unused == 0) throw new RuleException("There is no freeze to end.");

            await MoveEndAsync(subscription, -unused);
            if (today > subscription.FrozenFrom)
                subscription.FrozenTo = today.AddDays(-1);
            else
                subscription.FrozenFrom = subscription.FrozenTo = null;

            await _context.SaveChangesAsync();
            return subscription;
        }

        private Task<MemberSubscription?> ForFreezeAsync(int id)
            => _context.MemberSubscriptions
                .Include(s => s.Payments)
                .Include(s => s.Member)
                .Include(s => s.MembershipPlan)
                .FirstOrDefaultAsync(s => s.Id == id);

        // Renewals already bought move with it, so they neither overlap nor lose days.
        private async Task MoveEndAsync(MemberSubscription subscription, int days)
        {
            var later = await _context.MemberSubscriptions
                .Where(s => s.MemberId == subscription.MemberId && s.SubscriptionStartDate > subscription.SubscriptionEndDate)
                .ToListAsync();
            foreach (var next in later)
            {
                next.SubscriptionStartDate = next.SubscriptionStartDate.AddDays(days);
                next.SubscriptionEndDate = next.SubscriptionEndDate.AddDays(days);
                next.FrozenFrom = next.FrozenFrom?.AddDays(days);
                next.FrozenTo = next.FrozenTo?.AddDays(days);
                next.ModifyDate = DateTime.UtcNow;
            }

            subscription.SubscriptionEndDate = subscription.SubscriptionEndDate.AddDays(days);
            subscription.FrozenDays += days;
            subscription.ModifyDate = DateTime.UtcNow;
        }

        private async Task EnsureNoOverlapAsync(int memberId, DateOnly start, DateOnly end, int ownId)
        {
            if (await _context.MemberSubscriptions.AnyAsync(s => s.MemberId == memberId && s.Id != ownId
                    && s.SubscriptionStartDate <= end && s.SubscriptionEndDate >= start))
                throw new RuleException("Membership overlaps an existing one.");
        }

        private async Task EnsureNameFreeAsync(string name, int ownId)
        {
            if (await _context.MembershipPlans.AnyAsync(p => p.Name == name && p.Id != ownId))
                throw new RuleException("A plan with this name already exists.");
        }

        private static void Apply(MembershipPlan plan, MembershipPlanRequest request)
        {
            plan.Name = request.Name;
            plan.DurationMonths = request.DurationMonths;
            plan.Price = request.Price;
            plan.JoiningFee = request.JoiningFee;
            plan.IsActive = request.IsActive;
        }
    }
}
