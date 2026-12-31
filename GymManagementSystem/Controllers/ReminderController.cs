using GymManagementSystem.Entities;
using GymManagementSystem.DTOs;
using GymManagementSystem.Helpers;
using GymManagementSystem.Rules;
using GymManagementSystem.Services;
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
        private readonly MemberSms _sms;
        private readonly ApplicationDbContext _context;

        public ReminderController(MemberSms sms, ApplicationDbContext context)
        {
            _sms = sms;
            _context = context;
        }

        [HttpGet("settings")]
        [Authorize(Roles = Roles.Owner)]
        public async Task<IActionResult> GetSettings()
        {
            var gym = await _context.GymTenants.AsNoTracking().FirstAsync(g => g.Id == _context.CurrentGymId);
            var data = new { Days = ReminderSchedule.Parse(gym.ReminderDays), Preview = await _sms.PreviewAsync(gym.Id) };

            return Ok(new { Success = true, Message = "Reminder settings fetched", Data = data });
        }

        [HttpPut("settings")]
        [Authorize(Roles = Roles.Owner)]
        public async Task<IActionResult> SaveSettings(ReminderSettingsRequest request)
        {
            var gym = await _context.GymTenants.FirstAsync(g => g.Id == _context.CurrentGymId);
            gym.ReminderDays = ReminderSchedule.Format(request.Days);
            await _context.SaveChangesAsync();

            return Ok(new { Success = true, Message = "Reminder settings saved", Data = ReminderSchedule.Parse(gym.ReminderDays) });
        }

        [HttpPost("send/{memberId:int}")]
        public async Task<IActionResult> Send(int memberId)
        {
            var member = await _context.Members.AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == memberId);

            if (member?.Mobile is null)
                return NotFound(new { Success = false, Message = "Member with a mobile number not found" });

            var error = await _sms.ReminderAsync(member);

            return error is null
                ? Ok(new { Success = true, Message = "Reminder SMS queued", Data = true })
                : StatusCode(StatusCodes.Status502BadGateway, new { Success = false, Message = error });
        }
    }
}
