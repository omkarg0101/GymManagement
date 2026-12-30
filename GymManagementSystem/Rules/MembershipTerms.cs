namespace GymManagementSystem.Rules;

// Every pricing and period rule of a membership. Plain values only, so it needs no database to test.
public static class MembershipTerms
{
    // With no requested date a renewal starts the day after the current membership ends.
    public static DateOnly Start(DateOnly? requested, DateOnly today, DateOnly? lastEnd)
        => requested ?? (lastEnd >= today ? lastEnd.Value.AddDays(1) : today);

    public static DateOnly End(DateOnly start, int months) => start.AddMonths(months).AddDays(-1);

    // The term that was sold, which the plan may no longer have.
    public static int Months(DateOnly start, DateOnly end)
    {
        var next = end.AddDays(1);
        return (next.Year - start.Year) * 12 + next.Month - start.Month;
    }

    // No default: what the request says is what is charged.
    public static decimal JoiningFee(bool isFirst, decimal? requested)
    {
        if (!isFirst && requested > 0)
            throw new RuleException("A joining fee applies only to a member's first membership.");

        return requested ?? 0;
    }

    // Only the owner may charge anything other than the fee they set on the plan.
    public static void EnsureMayCharge(bool isOwner, bool isFirst, decimal fee, decimal planFee)
    {
        if (!isOwner && isFirst && fee != planFee)
            throw new ForbiddenException($"Only the owner can change the joining fee. This plan's fee is {planFee:0.##}.");
    }

    public static void EnsurePaidWithinTotal(decimal total, decimal paid)
    {
        if (paid > total)
            throw new RuleException($"Payments of {paid:0.##} would exceed the membership total of {total:0.##}.");
    }
}
