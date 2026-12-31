namespace GymManagementSystem.Rules;

// Pausing a membership. Plain values only, so it needs no database to test.
public static class Freeze
{
    public const int MaxDays = 180;

    public static void EnsureValid(DateOnly start, DateOnly end, DateOnly? frozenTo, DateOnly from, int days)
    {
        if (days is < 1 or > MaxDays)
            throw new RuleException($"Freeze from 1 to {MaxDays} days.");
        if (from < start || from > end)
            throw new RuleException("The freeze must start within the membership.");
        if (from <= frozenTo)
            throw new RuleException("This membership is already frozen for those dates.");
    }

    // Days given back if the freeze ends today. Today counts: the member is back.
    public static int Unused(DateOnly from, DateOnly to, DateOnly today)
        => Math.Max(0, to.DayNumber - (today > from ? today : from).DayNumber + 1);
}
