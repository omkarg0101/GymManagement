namespace GymManagementSystem.Rules;

// What a member owes. Plain values only, so it needs no database to test.
public static class Dues
{
    // Someone gone longer than this is treated as having left, not as owing a renewal.
    public const int RenewalWindowDays = 90;

    // A balance is late from the day the membership started; future memberships are not due yet.
    public static int? BalanceDaysLate(DateOnly start, decimal balance, DateOnly today)
        => balance > 0 && start <= today ? today.DayNumber - start.DayNumber : null;

    // A renewal is late from the day after the last membership ended.
    public static int? RenewalDaysLate(DateOnly lastEnd, DateOnly today)
    {
        var days = today.DayNumber - lastEnd.DayNumber;
        return days is > 0 and <= RenewalWindowDays ? days : null;
    }
}
