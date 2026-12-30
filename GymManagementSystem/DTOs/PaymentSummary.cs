namespace GymManagementSystem.DTOs
{
    // MembershipId set = unpaid balance to collect; null = lapsed, to renew.
    public record OverdueItem(int MemberId, string FullName, string? Mobile, int? MembershipId,
        int PlanId, string PlanName, decimal Amount, int DaysLate);

    // The totals are null for staff; they get only the list to work through.
    public record PaymentSummary(decimal? CollectedThisMonth, decimal? ToCollect, int? MembersDue,
        IReadOnlyList<OverdueItem> Overdue);
}
