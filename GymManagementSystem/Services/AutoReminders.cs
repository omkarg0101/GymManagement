using GymManagementSystem.Entities;
using GymManagementSystem.Rules;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Services
{
    // Texts members whose membership ends in one of the days their gym picked.
    // shortcut: runs inside the web app, so a sleeping host sends nothing and a missed day is not
    // made up; move to a scheduled job if that matters.
    public class AutoReminders : BackgroundService
    {
        private readonly IServiceScopeFactory _scopes;
        private readonly GymCalendar _calendar;
        private readonly ILogger<AutoReminders> _logger;

        public AutoReminders(IServiceScopeFactory scopes, GymCalendar calendar, ILogger<AutoReminders> logger)
        {
            _scopes = scopes;
            _calendar = calendar;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stop)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromMinutes(30));
            try
            {
                do
                {
                    try
                    {
                        if (ReminderSchedule.SendingHours(_calendar.Now)) await RunAsync(stop);
                    }
                    catch (Exception e) when (e is not OperationCanceledException)
                    {
                        _logger.LogError(e, "Automatic reminders failed");
                    }
                }
                while (await timer.WaitForNextTickAsync(stop));
            }
            catch (OperationCanceledException) { }
        }

        public async Task RunAsync(CancellationToken stop)
        {
            var today = _calendar.Today;

            List<GymTenant> gyms;
            using (var scope = _scopes.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                gyms = await db.GymTenants.AsNoTracking()
                    .Where(g => g.IsActive && g.ReminderDays != null)
                    .ToListAsync(stop);
            }

            foreach (var gym in gyms)
            {
                using var scope = _scopes.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.ActingGymId = gym.Id;
                if (!await db.GymSubscriptions.Running(gym.Id, today).AnyAsync(stop)) continue;

                var ends = ReminderSchedule.Parse(gym.ReminderDays).Select(d => today.AddDays(d)).ToList();
                var since = _calendar.DayStartUtc;
                // One SMS a day per member, so a restart or the next tick does not repeat it.
                var members = await db.Members.AsNoTracking()
                    .Where(m => m.IsActive && m.Mobile != null && m.Mobile != ""
                        && m.MemberSubscriptions.Any()
                        && ends.Contains(m.MemberSubscriptions.Max(s => s.SubscriptionEndDate))
                        && !db.WhatsAppLogs.Any(l => l.MemberId == m.Id && l.SentDate >= since))
                    .ToListAsync(stop);

                var sms = scope.ServiceProvider.GetRequiredService<MemberSms>();
                var failedInRow = 0;
                foreach (var member in members)
                {
                    stop.ThrowIfCancellationRequested();
                    failedInRow = await sms.ReminderAsync(member, expiryOnly: true) is null ? 0 : failedInRow + 1;
                    if (failedInRow == 3) break; // the SMS phone or limit is the problem
                }
            }
        }
    }
}
