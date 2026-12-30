using GymManagementSystem.Entities;
using GymManagementSystem.Rules;
using Microsoft.Extensions.Configuration;

namespace GymManagementSystem.Tests;

public class MembershipTermsTests
{
    private static DateOnly D(string s) => DateOnly.Parse(s);

    [Fact]
    public void Renewal_starts_after_the_running_membership()
    {
        Assert.Equal(D("2027-02-01"), MembershipTerms.Start(null, D("2027-01-10"), D("2027-01-31")));
        Assert.Equal(D("2027-03-10"), MembershipTerms.Start(null, D("2027-03-10"), D("2027-01-31")));
        Assert.Equal(D("2027-01-05"), MembershipTerms.Start(D("2027-01-05"), D("2027-01-10"), D("2027-01-31")));
    }

    [Theory]
    [InlineData("2027-01-01", 1)]
    [InlineData("2027-01-31", 1)]
    [InlineData("2027-11-15", 3)]
    [InlineData("2028-02-29", 12)]
    public void The_sold_term_can_be_read_back(string start, int months)
        => Assert.Equal(months, MembershipTerms.Months(D(start), MembershipTerms.End(D(start), months)));

    [Fact]
    public void Joining_fee_is_what_was_sent_and_only_on_the_first_membership()
    {
        Assert.Equal(200, MembershipTerms.JoiningFee(true, 200));
        Assert.Equal(0, MembershipTerms.JoiningFee(true, null));
        Assert.Equal(0, MembershipTerms.JoiningFee(false, null));
        Assert.Throws<RuleException>(() => MembershipTerms.JoiningFee(false, 200));
    }

    [Fact]
    public void Staff_must_charge_the_plan_fee()
    {
        MembershipTerms.EnsureMayCharge(isOwner: false, isFirst: true, fee: 200, planFee: 200);
        MembershipTerms.EnsureMayCharge(isOwner: false, isFirst: false, fee: 0, planFee: 200);
        MembershipTerms.EnsureMayCharge(isOwner: true, isFirst: true, fee: 0, planFee: 200);
        Assert.Throws<ForbiddenException>(() => MembershipTerms.EnsureMayCharge(false, true, 0, 200));
    }

    [Fact]
    public void Payments_stay_within_the_total()
    {
        MembershipTerms.EnsurePaidWithinTotal(1200, 1200);
        Assert.Throws<RuleException>(() => MembershipTerms.EnsurePaidWithinTotal(1200, 1201));
    }
}

public class DuesTests
{
    private static DateOnly D(string s) => DateOnly.Parse(s);

    [Fact]
    public void A_balance_is_late_from_the_start_date()
    {
        Assert.Equal(0, Dues.BalanceDaysLate(D("2027-01-10"), 500, D("2027-01-10")));
        Assert.Equal(5, Dues.BalanceDaysLate(D("2027-01-05"), 500, D("2027-01-10")));
        Assert.Null(Dues.BalanceDaysLate(D("2027-01-05"), 0, D("2027-01-10")));
        Assert.Null(Dues.BalanceDaysLate(D("2027-01-11"), 500, D("2027-01-10")));
    }

    [Fact]
    public void A_renewal_is_due_after_the_end_date_for_a_limited_time()
    {
        Assert.Null(Dues.RenewalDaysLate(D("2027-01-10"), D("2027-01-10")));
        Assert.Equal(1, Dues.RenewalDaysLate(D("2027-01-09"), D("2027-01-10")));
        Assert.Equal(90, Dues.RenewalDaysLate(D("2027-01-10"), D("2027-04-10")));
        Assert.Null(Dues.RenewalDaysLate(D("2027-01-10"), D("2027-04-11")));
    }
}

public class GymCalendarTests
{
    private class At(string utc) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => DateTimeOffset.Parse(utc);
    }

    [Fact]
    public void Today_turns_over_at_midnight_in_India()
    {
        var config = new ConfigurationBuilder().Build();

        Assert.Equal(new DateOnly(2027, 1, 1), new GymCalendar(new At("2026-12-31T18:30:00Z"), config).Today);
        Assert.Equal(new DateOnly(2026, 12, 31), new GymCalendar(new At("2026-12-31T18:29:00Z"), config).Today);
    }

    [Fact]
    public void A_subscription_runs_from_its_first_to_its_last_day()
    {
        var all = new[]
        {
            new GymSubscription { GymTenantId = 1, IsActive = true,
                SubscriptionStartDate = new(2027, 1, 1), SubscriptionEndDate = new(2027, 1, 31) }
        }.AsQueryable();

        Assert.Single(all.Running(1, new(2027, 1, 1)));
        Assert.Single(all.Running(1, new(2027, 1, 31)));
        Assert.Empty(all.Running(1, new(2027, 2, 1)));
        Assert.Empty(all.Running(2, new(2027, 1, 1)));
    }
}
