using GymManagementSystem.Entities;

namespace GymManagementSystem.Rules;

// "Today" for the gyms. Stored timestamps stay UTC; only calendar dates use this zone.
public class GymCalendar
{
    private readonly TimeProvider _time;
    private readonly TimeZoneInfo _zone;

    public GymCalendar(TimeProvider time, IConfiguration config)
    {
        _time = time;
        _zone = TimeZoneInfo.FindSystemTimeZoneById(config["Gym:TimeZone"] ?? "Asia/Kolkata");
    }

    public DateOnly Today
        => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(_time.GetUtcNow(), _zone).DateTime);

    public TimeOnly Now
        => TimeOnly.FromDateTime(TimeZoneInfo.ConvertTime(_time.GetUtcNow(), _zone).DateTime);

    public DateTime DayStartUtc
        => TimeZoneInfo.ConvertTimeToUtc(Today.ToDateTime(TimeOnly.MinValue), _zone);

    // The UTC instant the current month began for the gyms, to compare with stored timestamps.
    public DateTime MonthStartUtc
        => TimeZoneInfo.ConvertTimeToUtc(new DateTime(Today.Year, Today.Month, 1), _zone);
}

public static class GymSubscriptionRules
{
    // The one definition of "this gym's subscription is running".
    public static IQueryable<GymSubscription> Running(
        this IQueryable<GymSubscription> subscriptions, int gymTenantId, DateOnly today)
        => subscriptions.Where(s => s.GymTenantId == gymTenantId && s.IsActive
            && s.SubscriptionStartDate <= today && s.SubscriptionEndDate >= today);
}
