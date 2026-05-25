using GymManagementSystem.Entities;
using GymManagementSystem.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MemberSubscriptionController : ControllerBase
    {
        private readonly IMemberSubscriptionService _subscriptionService;

        public MemberSubscriptionController(
            IMemberSubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService;
        }

        private int GetGymTenantId()
            => Convert.ToInt32(User.FindFirst("GymTenantId")?.Value);

        // GET api/membersubscription
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var gymTenantId = GetGymTenantId();
            var result = await _subscriptionService.GetAllAsync(gymTenantId);

            return Ok(new { Success = true, Message = "Subscriptions fetched", Data = result });
        }

        // GET api/membersubscription/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _subscriptionService.GetByIdAsync(id);

            if (result is null)
                return NotFound(new { Success = false, Message = "Subscription not found" });

            return Ok(new { Success = true, Message = "Subscription fetched", Data = result });
        }

        // GET api/membersubscription/member/5/active
        [HttpGet("member/{memberId:int}/active")]
        public async Task<IActionResult> GetActive(int memberId)
        {
            var result = await _subscriptionService.GetActiveSubscriptionAsync(memberId);

            if (result is null)
                return NotFound(new { Success = false, Message = "No active subscription found" });

            return Ok(new { Success = true, Message = "Active subscription fetched", Data = result });
        }

        // POST api/membersubscription
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] MemberSubscription subscription)
        {
            if (subscription.MemberId <= 0)
                return BadRequest(new { Success = false, Message = "Valid MemberId is required." });

            try
            {
                var result = await _subscriptionService.AddAsync(subscription);
                return Ok(new
                {
                    Success = true,
                    Message = "Subscription added and member activated successfully",
                    Data = result
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
        }

        // PUT api/membersubscription/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] MemberSubscription subscription)
        {
            try
            {
                var result = await _subscriptionService.UpdateAsync(id, subscription);

                if (result is null)
                    return NotFound(new { Success = false, Message = "Subscription not found" });

                return Ok(new { Success = true, Message = "Subscription updated", Data = result });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
        }

        // DELETE api/membersubscription/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _subscriptionService.DeleteAsync(id);

            return Ok(new
            {
                Success = deleted,
                Message = deleted ? "Deleted successfully" : "Subscription not found",
                Data = deleted
            });
        }
    }
}
