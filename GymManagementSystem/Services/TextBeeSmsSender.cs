using System.Net;
using System.Net.Http.Json;
using GymManagementSystem.Interface;

namespace GymManagementSystem.Services
{
    // Sends through the Android phone linked to the textbee.dev account.
    public class TextBeeSmsSender : ISmsSender
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;
        private readonly ILogger<TextBeeSmsSender> _logger;

        public TextBeeSmsSender(HttpClient http, IConfiguration config, ILogger<TextBeeSmsSender> logger)
        {
            _http = http;
            _config = config;
            _logger = logger;
        }

        public async Task<string?> SendAsync(string mobileNumber, string message)
        {
            var apiKey = _config["Sms:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey)) return "SMS is not set up on the server.";

            using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.textbee.dev/api/v1/gateway/send-sms")
            {
                // Without a device id, textbee uses the account's default phone.
                Content = JsonContent.Create(new { recipients = new[] { mobileNumber }, message })
            };
            request.Headers.Add("x-api-key", apiKey);

            try
            {
                using var response = await _http.SendAsync(request);
                if (response.IsSuccessStatusCode) return null;

                _logger.LogWarning("textbee refused an SMS: {Status} {Body}",
                    (int)response.StatusCode, await response.Content.ReadAsStringAsync());

                return response.StatusCode switch
                {
                    HttpStatusCode.TooManyRequests => "The SMS limit for today or this month is used up.",
                    HttpStatusCode.Unauthorized => "The SMS key on the server is not valid.",
                    _ => "The SMS was not sent. Check that the SMS phone is on and online."
                };
            }
            catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
            {
                _logger.LogWarning(e, "textbee could not be reached");
                return "The SMS service did not respond. It may or may not have been sent.";
            }
        }
    }
}
