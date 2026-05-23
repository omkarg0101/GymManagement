using GymManagementSystem.Entities;
using GymManagementSystem.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        private int GetGymTenantId()
            => Convert.ToInt32(User.FindFirst("GymTenantId")?.Value);

        // GET api/members
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var gymTenantId = GetGymTenantId();
            var result = await _memberService.GetAllAsync(gymTenantId);

            return Ok(new { Success = true, Message = "Members fetched", Data = result });
        }

        // GET api/members/active
        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var gymTenantId = GetGymTenantId();
            var result = await _memberService.GetActiveAsync(gymTenantId);

            return Ok(new { Success = true, Message = "Active members fetched", Data = result });
        }

        // GET api/members/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _memberService.GetByIdAsync(id);

            if (result is null)
                return NotFound(new { Success = false, Message = "Member not found" });

            return Ok(new { Success = true, Message = "Member fetched", Data = result });
        }

        // POST api/members
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Member member)
        {
            member.GymTenantId = GetGymTenantId();
            try
            {
                var result = await _memberService.AddAsync(member);
                return Ok(new { Success = true, Message = "Member added", Data = result });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
        }

        // PUT api/members
        [HttpPut]
        public async Task<IActionResult> Update(int id,[FromBody] Member member)
        {
            var result = await _memberService.UpdateAsync(id,member);

            if (result is null)
                return NotFound(new { Success = false, Message = "Member not found" });

            return Ok(new { Success = true, Message = "Member updated", Data = result });
        }

        // DELETE api/members/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            //var gymTenantId = GetGymTenantId();
            var deleted = await _memberService.DeleteAsync(id);

            return Ok(new
            {
                Success = deleted,
                Message = deleted ? "Deleted successfully" : "Member not found",
                Data = deleted
            });
        }

        // GET api/members/expiring
        //[HttpGet("expiring")]
        //public async Task<IActionResult> Expiring()
        //{
        //    var gymTenantId = GetGymTenantId();
        //    var result = await _memberService.ExpiringMembersAsync(gymTenantId);

        //    return Ok(new { Success = true, Message = "Expiring members", Data = result });
        //}
    }
}
