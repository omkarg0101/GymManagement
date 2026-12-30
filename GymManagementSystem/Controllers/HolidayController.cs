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
    public class HolidayController : ControllerBase
    {
        private readonly HolidayService _service;

        public HolidayController(HolidayService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(new { Success = true, Message = "Holidays fetched", Data = await _service.GetAllAsync() });

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
            => Found(await _service.GetByIdAsync(id), "Holiday fetched", "Holiday");

        [HttpPost]
        public async Task<IActionResult> Add(HolidayRequest request)
            => Ok(new { Success = true, Message = "Holiday added", Data = await _service.AddAsync(request) });

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, HolidayRequest request)
            => Found(await _service.UpdateAsync(id, request), "Holiday updated", "Holiday");

        [HttpDelete("{id:int}")]
        [Authorize(Roles = Roles.Owner)]
        public async Task<IActionResult> Delete(int id)
            => Deleted(await _service.DeleteAsync(id), "Holiday");

        private IActionResult Found(object? data, string message, string what)
            => data is null
                ? NotFound(new { Success = false, Message = $"{what} not found" })
                : Ok(new { Success = true, Message = message, Data = data });

        private IActionResult Deleted(bool deleted, string what)
            => Found(deleted ? true : null, "Deleted successfully", what);
    }
}
