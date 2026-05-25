using GymManagementSystem.Entities;
using GymManagementSystem.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GymTenantsSubscriptionController : ControllerBase
    {
        private readonly IGymTenantsSubscriptionService _subscriptionService;

        public GymTenantsSubscriptionController(
            IGymTenantsSubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService;
        }

        private int GetGymTenantId()
            => Convert.ToInt32(User.FindFirst("GymTenantId")?.Value);

        // GET api/gymtenantssubscription
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var gymTenantId = GetGymTenantId();
            var result = await _subscriptionService.GetAllAsync(gymTenantId);

            return Ok(new { Success = true, Message = "Subscriptions fetched", Data = result });
        }

        // GET api/gymtenantssubscription/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _subscriptionService.GetByIdAsync(id);

            if (result is null)
                return NotFound(new { Success = false, Message = "Subscription not found" });

            return Ok(new { Success = true, Message = "Subscription fetched", Data = result });
        }

        // GET api/gymtenantssubscription/active
        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var gymTenantId = GetGymTenantId();
            var result = await _subscriptionService.GetActiveSubscriptionAsync(gymTenantId);

            if (result is null)
                return NotFound(new { Success = false, Message = "No active subscription found" });

            return Ok(new { Success = true, Message = "Active subscription fetched", Data = result });
        }

        // POST api/gymtenantssubscription
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] GymTenantsSubscription subscription)
        {
            if (subscription.GymTenantId <= 0)
                return BadRequest(new { Success = false, Message = "Valid GymTenantId is required." });

            try
            {
                var result = await _subscriptionService.AddAsync(subscription);
                return Ok(new
                {
                    Success = true,
                    Message = "Subscription added and gym activated successfully",
                    Data = result
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
        }

        // PUT api/gymtenantssubscription/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] GymTenantsSubscription subscription)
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

        // DELETE api/gymtenantssubscription/5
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
