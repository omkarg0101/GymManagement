using GymManagementSystem.Services;
using GymManagementSystem.DTOs;
using GymManagementSystem.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.Subscribed)]
    [Authorize(Roles = Roles.Owner)]
    public class StaffController : ControllerBase
    {
        private readonly StaffService _service;

        public StaffController(StaffService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(new { Success = true, Message = "Staff fetched", Data = await _service.GetAllAsync(User.GymTenantId()) });

        [HttpPost]
        public async Task<IActionResult> Add(StaffDto dto)
        {
            var result = await _service.AddAsync(dto, User.GymTenantId());
            return Ok(new { Success = true, Message = "Staff added", Data = result });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, StaffDto dto)
        {
            var result = await _service.UpdateAsync(id, dto, User.GymTenantId());

            if (result is null)
                return NotFound(new { Success = false, Message = "Staff not found" });

            return Ok(new { Success = true, Message = "Staff updated", Data = result });
        }
    }
}
