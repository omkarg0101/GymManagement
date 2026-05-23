using GymManagementSystem.Entities;
using GymManagementSystem.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HolidayController : ControllerBase
    {
        private readonly IHolidayService _holidayService;

        public HolidayController(IHolidayService holidayService)
        {
            _holidayService = holidayService;
        }

        private int GetGymTenantId()
            => Convert.ToInt32(User.FindFirst("GymTenantId")?.Value);

        // GET api/holiday
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _holidayService.GetAllAsync();

            return Ok(new { Success = true, Message = "Holidays fetched", Data = result });
        }

        // GET api/holiday/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _holidayService.GetByIdAsync(id);

            if (result is null)
                return NotFound(new { Success = false, Message = "Holiday not found" });

            return Ok(new { Success = true, Message = "Holiday fetched", Data = result });
        }

        // POST api/holiday
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Holiday holiday)
        {
            try
            {
                var result = await _holidayService.AddAsync(holiday);
                return Ok(new { Success = true, Message = "Holiday added", Data = result });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
        }

        // PUT api/holiday/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Holiday holiday)
        {
            var result = await _holidayService.UpdateAsync(id, holiday);

            if (result is null)
                return NotFound(new { Success = false, Message = "Holiday not found" });

            return Ok(new { Success = true, Message = "Holiday updated", Data = result });
        }

        // DELETE api/holiday/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _holidayService.DeleteAsync(id);

            return Ok(new
            {
                Success = deleted,
                Message = deleted ? "Deleted successfully" : "Holiday not found",
                Data = deleted
            });
        }
    }
}
