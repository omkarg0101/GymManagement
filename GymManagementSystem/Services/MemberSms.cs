using System.Globalization;
using GymManagementSystem.Entities;
using GymManagementSystem.Interface;
using GymManagementSystem.Rules;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Services
{
    // Writes the texts members get, sends them and logs each one.
    public class MemberSms
    {
        private readonly ApplicationDbContext _context;
        private readonly ISmsSender _sender;
        private readonly IConfiguration _config;
        private readonly ILogger<MemberSms> _logger;
        private readonly GymCalendar _calendar;

        public MemberSms(ApplicationDbContext context, ISmsSender sender, IConfiguration config, ILogger<MemberSms> logger, GymCalendar calendar)
        {
            _context = context;
            _sender = sender;
            _config = config;
            _logger = logger;
            _calendar = calendar;
        }

        // Each returns null when sent or not needed, otherwise why not. None of them throws.
        // expiryOnly: automatic reminders are about the end date, even for someone who owes money.
        public Task<string?> ReminderAsync(Member member, bool expiryOnly = false) => SafelyAsync(member.Id, async () =>
        {
            var memberships = await _context.MemberSubscriptions.AsNoTracking()
                .Include(s => s.Payments)
                .Where(s => s.MemberId == member.Id)
                .OrderByDescending(s => s.SubscriptionEndDate)
                .ToListAsync();
            if (memberships.Count == 0) return "This member has no membership to remind about.";

            var last = memberships[0];
            // The same unpaid amounts the overdue list counts.
            var due = memberships
                .Where(s => Dues.BalanceDaysLate(s.SubscriptionStartDate, s.TotalAmount - s.AmountPaid, _calendar.Today) is not null)
                .Sum(s => s.TotalAmount - s.AmountPaid);

            var (setting, text) = due > 0 && !expiryOnly
                ? ("Sms:DueTemplate", "Hello {name}, Rs {balance} is due at {gym}. Membership end date: {end}.")
                : last.SubscriptionEndDate < _calendar.Today
                ? ("Sms:ExpiredTemplate", "Hi {first}! Your membership expired on {end}. Please contact {gym} to renew.")
                : ("Sms:ReminderTemplate", ReminderText);

            return await SendAsync(member, setting, text,
                ("{end}", Day(last.SubscriptionEndDate)), ("{balance}", Money(due)),
                ("{when}", When(last.SubscriptionEndDate.DayNumber - _calendar.Today.DayNumber)),
                ("{first}", member.FullName.Trim().Split(' ')[0]));
        });

        // Only for a new member's first membership. A renewal is confirmed by its receipt.
        public Task<string?> WelcomeAsync(int membershipId) => SafelyAsync(membershipId, async () =>
        {
            var membership = await LoadAsync(membershipId);
            var renewal = await _context.MemberSubscriptions
                .AnyAsync(s => s.MemberId == membership.MemberId && s.Id != membershipId);

            return renewal ? null : await SendAsync(membership.Member, "Sms:WelcomeTemplate",
                "Hello {name}, welcome to {gym}. Membership: {start} to {end}. Paid Rs {paid}, due Rs {balance}.",
                Details(membership));
        });

        public Task<string?> ReceiptAsync(Payment payment) => SafelyAsync(payment.MemberSubscriptionId, async () =>
        {
            var membership = await LoadAsync(payment.MemberSubscriptionId);

            // "Rs", not the rupee sign, which would more than halve the characters that fit in one SMS.
            return await SendAsync(membership.Member, "Sms:ReceiptTemplate",
                "Hello {name}, {gym} received Rs {amount}. Membership: {start} to {end}. Paid Rs {paid}, due Rs {balance}.",
                [("{amount}", Money(payment.Amount)), .. Details(membership)]);
        });

        private const string ReminderText = "Hi {first}! Your membership expires {when}. Please contact {gym} to renew.";

        // The expiry reminder with the gym filled in and "{when}" left for the screen to show.
        public async Task<string> PreviewAsync(int gymTenantId)
        {
            var gymName = await _context.GymTenants.Where(g => g.Id == gymTenantId)
                .Select(g => g.GymName).FirstAsync();
            return (_config["Sms:ReminderTemplate"] ?? ReminderText)
                .Replace("{first}", "Priya").Replace("{name}", "Priya").Replace("{gym}", gymName);
        }

        public static string Money(decimal amount)
            => amount.ToString("#,##0.##", CultureInfo.GetCultureInfo("en-IN"));

        public static string When(int daysLeft)
            => daysLeft == 0 ? "today" : daysLeft == 1 ? "in 1 day" : $"in {daysLeft} days";

        private static string Day(DateOnly date) => date.ToString("d MMM yyyy", CultureInfo.InvariantCulture);

        private static (string, string)[] Details(MemberSubscription membership) =>
        [
            ("{start}", Day(membership.SubscriptionStartDate)),
            ("{end}", Day(membership.SubscriptionEndDate)),
            ("{paid}", Money(membership.AmountPaid)),
            ("{balance}", Money(membership.TotalAmount - membership.AmountPaid))
        ];

        private Task<MemberSubscription> LoadAsync(int membershipId)
            => _context.MemberSubscriptions.AsNoTracking()
                .Include(s => s.Member).Include(s => s.Payments)
                .FirstAsync(s => s.Id == membershipId);

        // The member or payment is already saved. A failure here must not make the desk save it twice.
        private async Task<string?> SafelyAsync(int id, Func<Task<string?>> send)
        {
            try
            {
                return await send();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "SMS for record {Id} failed", id);
                return "The SMS was not sent.";
            }
        }

        private async Task<string?> SendAsync(Member member, string setting, string fallback,
            params (string Key, string Value)[] values)
        {
            if (string.IsNullOrWhiteSpace(member.Mobile)) return "Member has no mobile number.";

            var gymName = await _context.GymTenants.Where(g => g.Id == member.GymTenantId)
                .Select(g => g.GymName).FirstAsync();
            var message = (_config[setting] ?? fallback)
                .Replace("{name}", member.FullName)
                .Replace("{gym}", gymName);
            foreach (var (key, value) in values) message = message.Replace(key, value);

            var error = await _sender.SendAsync(member.Mobile, message);

            // The table keeps its old name; it logs every SMS.
            _context.WhatsAppLogs.Add(new WhatsAppLog
            {
                GymTenantId = member.GymTenantId,
                MemberId = member.Id,
                MobileNumber = member.Mobile,
                MessageBody = message,
                SentDate = DateTime.UtcNow,
                Status = error is null ? "Sent" : "Failed",
                ErrorMessage = error
            });
            await _context.SaveChangesAsync();

            return error;
        }
    }
}
