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
}

public static class GymSubscriptionRules
{
    // The one definition of "this gym's subscription is running".
    public static IQueryable<GymSubscription> Running(
        this IQueryable<GymSubscription> subscriptions, int gymTenantId, DateOnly today)
        => subscriptions.Where(s => s.GymTenantId == gymTenantId && s.IsActive
            && s.SubscriptionStartDate <= today && s.SubscriptionEndDate >= today);
}
