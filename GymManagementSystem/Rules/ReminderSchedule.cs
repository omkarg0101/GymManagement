namespace GymManagementSystem.Rules;

// When automatic reminders go out. Plain values only, so it needs no database to test.
public static class ReminderSchedule
{
    public static readonly int[] Choices = [1, 2, 3, 5, 7, 14];

    public static int[] Parse(string? days)
        => (days ?? "").Split(',')
            .Select(d => int.TryParse(d, out var n) ? n : 0)
            .Where(Choices.Contains).Distinct().Order().ToArray();

    public static string? Format(IEnumerable<int> days)
    {
        var kept = Parse(string.Join(',', days));
        return kept.Length == 0 ? null : string.Join(',', kept);
    }

    // Nobody wants a gym text at night.
    public static bool SendingHours(TimeOnly now) => now.Hour is >= 10 and < 20;
}
