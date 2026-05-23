using GymManagementSystem.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReminderController : ControllerBase
    {
        private readonly IWhatsAppService _whatsAppService;

        public ReminderController(
            IWhatsAppService whatsAppService)
        {
            _whatsAppService = whatsAppService;
        }

        [HttpPost("send-whatsapp")]
        public async Task<IActionResult> SendWhatsApp(
            string mobile,
            string memberName)
        {
            var message =
                $"Hello {memberName}, your membership expires soon.";

            var result = await _whatsAppService
                .SendAsync(mobile, message);

            return Ok(new
            {
                Success = result,
                Message = "WhatsApp sent",
                Data = result
            });
        }
    }
}
