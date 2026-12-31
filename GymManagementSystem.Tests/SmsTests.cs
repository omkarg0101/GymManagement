using System.Net;
using GymManagementSystem.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace GymManagementSystem.Tests;

public class TextBeeSmsSenderTests
{
    private sealed class Fake(HttpStatusCode status) : HttpMessageHandler
    {
        public string? Sent;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Sent = $"{request.RequestUri} {request.Headers.GetValues("x-api-key").Single()} {await request.Content!.ReadAsStringAsync(token)}";
            return new HttpResponseMessage(status);
        }
    }

    private static TextBeeSmsSender Sender(Fake fake, string? key = "test-key") => new(
        new HttpClient(fake),
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["Sms:ApiKey"] = key }).Build(),
        NullLogger<TextBeeSmsSender>.Instance);

    [Fact]
    public async Task Posts_the_message_with_the_key()
    {
        var fake = new Fake(HttpStatusCode.OK);
        Assert.Null(await Sender(fake).SendAsync("9000000101", "Hi"));
        Assert.Equal("https://api.textbee.dev/api/v1/gateway/send-sms test-key {\"recipients\":[\"9000000101\"],\"message\":\"Hi\"}", fake.Sent);
    }

    [Fact]
    public async Task Reports_a_used_up_limit_and_a_missing_key()
    {
        Assert.Contains("limit", await Sender(new Fake(HttpStatusCode.TooManyRequests)).SendAsync("9000000101", "Hi"));

        var fake = new Fake(HttpStatusCode.OK);
        Assert.NotNull(await Sender(fake, key: null).SendAsync("9000000101", "Hi"));
        Assert.Null(fake.Sent);
    }
}

public class MemberSmsTests
{
    [Theory]
    [InlineData(0, "today")]
    [InlineData(1, "in 1 day")]
    [InlineData(3, "in 3 days")]
    public void Reminder_says_when_the_membership_expires(int daysLeft, string expected)
        => Assert.Equal(expected, MemberSms.When(daysLeft));

    [Theory]
    [InlineData(1500, "1,500")]
    [InlineData(100000, "1,00,000")]
    [InlineData(99.5, "99.5")]
    public void Writes_money_the_indian_way(double amount, string expected)
        => Assert.Equal(expected, MemberSms.Money((decimal)amount));
}

public class ReminderScheduleTests
{
    [Fact]
    public void Keeps_only_the_offered_days()
    {
        Assert.Equal("1,7", GymManagementSystem.Rules.ReminderSchedule.Format([7, 1, 7, 4, -1]));
        Assert.Null(GymManagementSystem.Rules.ReminderSchedule.Format([]));
    }

    [Theory]
    [InlineData(9, false)]
    [InlineData(10, true)]
    [InlineData(19, true)]
    [InlineData(20, false)]
    public void Sends_only_in_the_daytime(int hour, bool expected)
        => Assert.Equal(expected, GymManagementSystem.Rules.ReminderSchedule.SendingHours(new TimeOnly(hour, 0)));
}

public class FreezeTests
{
    private static readonly DateOnly Jan1 = new(2027, 1, 1);

    [Theory]
    [InlineData(1, 10)]   // not started yet: all days back
    [InlineData(5, 10)]   // starts today
    [InlineData(8, 7)]    // back on the fourth day
    [InlineData(20, 0)]   // already over
    public void Gives_back_the_days_not_used(int today, int expected)
        => Assert.Equal(expected, GymManagementSystem.Rules.Freeze.Unused(
            Jan1.AddDays(4), Jan1.AddDays(13), Jan1.AddDays(today - 1)));
}
