// Attendance is not needed yet. Uncomment to bring the endpoints back.
// using GymManagementSystem.Entities;
// using GymManagementSystem.Helpers;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
//
// namespace GymManagementSystem.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     [Authorize(Roles = Roles.Subscribed)]
//     public class AttendanceController : ControllerBase
//     {
//         private readonly ApplicationDbContext _context;
//
//         public AttendanceController(ApplicationDbContext context)
//         {
//             _context = context;
//         }
//
//         private IQueryable<Attendance> Owned()
//         {
//             var gymTenantId = User.GymTenantId();
//             return _context.Attendances.AsNoTracking().Where(a => a.Member.GymTenantId == gymTenantId);
//         }
//
//         [HttpPost("check-in/{memberId:int}")]
//         public async Task<IActionResult> CheckIn(int memberId)
//         {
//             var gymTenantId = User.GymTenantId();
//             var now = DateTime.UtcNow;
//             var today = DateOnly.FromDateTime(now);
//
//             var member = await _context.Members.AsNoTracking()
//                 .FirstOrDefaultAsync(m => m.Id == memberId && m.GymTenantId == gymTenantId && m.IsActive);
//             if (member is null)
//                 return NotFound(new { Success = false, Message = "Active member not found" });
//
//             if (!await _context.MemberSubscriptions.AnyAsync(s => s.MemberId == memberId
//                     && s.SubscriptionStartDate <= today && s.SubscriptionEndDate >= today))
//                 return BadRequest(new { Success = false, Message = "Membership has expired or not started" });
//
//             if (await Owned().AnyAsync(a => a.MemberId == memberId && a.CheckInUtc > now.AddHours(-1)))
//                 return BadRequest(new { Success = false, Message = "Already checked in within the last hour" });
//
//             var attendance = new Attendance { MemberId = memberId, CheckInUtc = now };
//             _context.Attendances.Add(attendance);
//             await _context.SaveChangesAsync();
//             attendance.Member = member; // for MemberName; set after saving so EF does not insert it
//
//             return Ok(new { Success = true, Message = "Checked in", Data = attendance });
//         }
//
//         // GET api/attendance?from=2027-01-01T00:00:00Z&to=...  Defaults to the last 24 hours.
//         // The client sends its own day boundaries, so no time zone is assumed here.
//         [HttpGet]
//         public async Task<IActionResult> Get(DateTimeOffset? from, DateTimeOffset? to, int? memberId)
//         {
//             var end = to?.UtcDateTime ?? DateTime.UtcNow;
//             var start = from?.UtcDateTime ?? end.AddDays(-1);
//
//             var result = await Owned()
//                 .Include(a => a.Member)
//                 .Where(a => a.CheckInUtc >= start && a.CheckInUtc <= end
//                          && (memberId == null || a.MemberId == memberId))
//                 .OrderByDescending(a => a.CheckInUtc)
//                 .Take(1000)
//                 .ToListAsync();
//
//             return Ok(new { Success = true, Message = "Attendance fetched", Data = result });
//         }
//     }
// }
