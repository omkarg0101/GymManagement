using GymManagementSystem.DTOs;
using GymManagementSystem.Helpers;
using GymManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GymSubscriptionController : ControllerBase
    {
        private readonly GymSubscriptionService _service;

        public GymSubscriptionController(GymSubscriptionService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> GetAll()
            => Ok(new { Success = true, Message = "Subscriptions fetched", Data = await _service.GetAllAsync() });

        [HttpGet("my")]
        [Authorize(Roles = Roles.Owner)]
        [Authorize(Roles = Roles.Gym)]
        public async Task<IActionResult> GetMine()
            => Ok(new { Success = true, Message = "Subscriptions fetched", Data = await _service.GetAllAsync(User.GymTenantId()) });

        [HttpGet("active")]
        [Authorize(Roles = Roles.Gym)]
        public async Task<IActionResult> GetActive()
            => Found(await _service.GetActiveSubscriptionAsync(User.GymTenantId()), "Active subscription fetched", "Active subscription");

        [HttpGet("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> GetById(int id)
            => Found(await _service.GetByIdAsync(id), "Subscription fetched", "Subscription");

        [HttpPost]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Add(GymSubscriptionRequest request)
            => Ok(new { Success = true, Message = "Subscription added", Data = await _service.AddAsync(request) });

        [HttpPut("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Update(int id, GymSubscriptionRequest request)
            => Found(await _service.UpdateAsync(id, request), "Subscription updated", "Subscription");

        [HttpDelete("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Delete(int id)
            => Deleted(await _service.DeleteAsync(id), "Subscription");

        private IActionResult Found(object? data, string message, string what)
            => data is null
                ? NotFound(new { Success = false, Message = $"{what} not found" })
                : Ok(new { Success = true, Message = message, Data = data });

        private IActionResult Deleted(bool deleted, string what)
            => Found(deleted ? true : null, "Deleted successfully", what);
    }
}
