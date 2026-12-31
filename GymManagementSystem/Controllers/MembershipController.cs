using GymManagementSystem.DTOs;
using GymManagementSystem.Helpers;
using GymManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.Subscribed)]
    public class MembershipController : ControllerBase
    {
        private readonly MembershipService _service;

        private readonly MemberSms _sms;

        public MembershipController(MembershipService service, MemberSms sms)
        {
            _service = service;
            _sms = sms;
        }

        [HttpGet("plans")]
        public async Task<IActionResult> GetPlans()
            => Ok(new { Success = true, Message = "Plans fetched", Data = await _service.GetPlansAsync() });

        [HttpPost("plans")]
        [Authorize(Roles = Roles.Owner)]
        public async Task<IActionResult> AddPlan(MembershipPlanRequest request)
            => Ok(new { Success = true, Message = "Plan added", Data = await _service.AddPlanAsync(request) });

        [HttpPut("plans/{id:int}")]
        [Authorize(Roles = Roles.Owner)]
        public async Task<IActionResult> UpdatePlan(int id, MembershipPlanRequest request)
            => Found(await _service.UpdatePlanAsync(id, request), "Plan updated", "Plan");

        // history with amounts paid
        [HttpGet("member/{memberId:int}")]
        public async Task<IActionResult> GetByMember(int memberId)
            => Ok(new { Success = true, Message = "Memberships fetched", Data = await _service.GetByMemberAsync(memberId) });

        // join or renew
        [HttpPost]
        public async Task<IActionResult> Subscribe(MemberSubscriptionDto dto)
        {
            var membership = await _service.SubscribeAsync(dto, User.IsInRole(Roles.Owner));
            await _sms.WelcomeAsync(membership.Id);
            return Ok(new { Success = true, Message = "Membership added", Data = membership });
        }

        // fix a wrong plan or start date
        [HttpPut("{id:int}")]
        [Authorize(Roles = Roles.Owner)]
        public async Task<IActionResult> Update(int id, MemberSubscriptionUpdateDto dto)
            => Found(await _service.UpdateAsync(id, dto), "Membership updated", "Membership");

        // pause and extend
        [HttpPost("{id:int}/freeze")]
        [Authorize(Roles = Roles.Owner)]
        public async Task<IActionResult> Freeze(int id, FreezeRequest request)
            => Found(await _service.FreezeAsync(id, request.From, request.Days), "Membership frozen", "Membership");

        // the member came back early
        [HttpDelete("{id:int}/freeze")]
        [Authorize(Roles = Roles.Owner)]
        public async Task<IActionResult> EndFreeze(int id)
            => Found(await _service.EndFreezeAsync(id), "Freeze ended", "Membership");

        private IActionResult Found(object? data, string message, string what)
            => data is null
                ? NotFound(new { Success = false, Message = $"{what} not found" })
                : Ok(new { Success = true, Message = message, Data = data });
    }
}
