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
    public class PaymentController : ControllerBase
    {
        private readonly PaymentService _service;

        private readonly MemberSms _sms;

        public PaymentController(PaymentService service, MemberSms sms)
        {
            _service = service;
            _sms = sms;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 50)
        {
            var (items, total) = await _service.GetAllAsync(
                Math.Clamp(page, 1, 100000), Math.Clamp(pageSize, 1, 200));

            return Ok(new { Success = true, Message = "Payments fetched", Data = items, Total = total });
        }

        [HttpGet("summary")]
        public async Task<IActionResult> Summary()
        {
            var summary = await _service.GetSummaryAsync();
            if (!User.IsInRole(Roles.Owner))
                summary = summary with { CollectedThisMonth = null, ToCollect = null, MembersDue = null };

            return Ok(new { Success = true, Message = "Summary fetched", Data = summary });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
            => Found(await _service.GetByIdAsync(id), "Payment fetched", "Payment");

        [HttpGet("member/{memberId:int}")]
        public async Task<IActionResult> GetByMember(int memberId)
            => Ok(new { Success = true, Message = "Member payments fetched", Data = await _service.GetByMemberIdAsync(memberId) });

        [HttpPost]
        public async Task<IActionResult> Add(PaymentRequest request)
        {
            var payment = await _service.AddAsync(request);
            await _sms.ReceiptAsync(payment);
            return Ok(new { Success = true, Message = "Payment added", Data = payment });
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = Roles.Owner)]
        public async Task<IActionResult> Update(int id, PaymentRequest request)
            => Found(await _service.UpdateAsync(id, request), "Payment updated", "Payment");

        [HttpDelete("{id:int}")]
        [Authorize(Roles = Roles.Owner)]
        public async Task<IActionResult> Delete(int id)
            => Deleted(await _service.DeleteAsync(id), "Payment");

        private IActionResult Found(object? data, string message, string what)
            => data is null
                ? NotFound(new { Success = false, Message = $"{what} not found" })
                : Ok(new { Success = true, Message = message, Data = data });

        private IActionResult Deleted(bool deleted, string what)
            => Found(deleted ? true : null, "Deleted successfully", what);
    }
}
