using GymManagementSystem.Entities;
using GymManagementSystem.Helpers;
using GymManagementSystem.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.Subscribed)]
    public class ReminderController : ControllerBase
    {
        private readonly IWhatsAppService _whatsAppService;
        private readonly ApplicationDbContext _context;

        public ReminderController(IWhatsAppService whatsAppService, ApplicationDbContext context)
        {
            _whatsAppService = whatsAppService;
            _context = context;
        }

        [HttpPost("send-whatsapp/{memberId:int}")]
        public async Task<IActionResult> SendWhatsApp(int memberId)
        {
            var gymTenantId = User.GymTenantId();
            var member = await _context.Members.AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == memberId);

            if (member?.Mobile is null)
                return NotFound(new { Success = false, Message = "Member with a mobile number not found" });

            var message = $"Hello {member.FullName}, your membership expires soon.";
            var result = await _whatsAppService.SendAsync(member.Mobile, message);

            _context.WhatsAppLogs.Add(new WhatsAppLog
            {
                GymTenantId = gymTenantId,
                MemberId = member.Id,
                MobileNumber = member.Mobile,
                MessageBody = message,
                SentDate = DateTime.UtcNow,
                Status = result ? "Sent" : "Failed"
            });
            await _context.SaveChangesAsync();

            return Ok(new { Success = result, Message = result ? "WhatsApp sent" : "WhatsApp failed", Data = result });
        }
    }
}
