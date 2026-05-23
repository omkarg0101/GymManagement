using GymManagementSystem.Interface;

namespace GymManagementSystem.Services
{
    public class WhatsAppService : IWhatsAppService
    {
        public async Task<bool> SendAsync(string mobileNumber,string message)
        {
            await Task.Delay(500);

            Console.WriteLine($"WhatsApp Sent To: {mobileNumber}");

            return true;
        }
    }
}
