using GymManagementSystem.Services;
using GymManagementSystem.DTOs;
using GymManagementSystem.Entities;
using GymManagementSystem.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GymTenantController : ControllerBase
    {
        private readonly GymTenantService _gymTenantService;

        public GymTenantController(GymTenantService gymTenantService)
        {
            _gymTenantService = gymTenantService;
        }

        // GET api/gymtenant
        [HttpGet]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> GetAll()
            => Ok(new { Success = true, Message = "Gyms fetched", Data = await _gymTenantService.GetAllAsync() });

        // GET api/gymtenant/me : the logged-in gym's own profile
        [HttpGet("me")]
        [Authorize(Roles = Roles.Gym)]
        public async Task<IActionResult> Me()
            => Ok(new { Success = true, Message = "Gym fetched", Data = await _gymTenantService.GetByIdAsync(User.GymTenantId()) });

        // GET api/gymtenant/active
        [HttpGet("active")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> GetActive()
            => Ok(new { Success = true, Message = "Active gyms fetched", Data = await _gymTenantService.GetActiveTenantsAsync() });

        // GET api/gymtenant/5
        [HttpGet("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _gymTenantService.GetByIdAsync(id);
            return result is null
                ? NotFound(new { Success = false, Message = "Gym not found" })
                : Ok(new { Success = true, Message = "Gym fetched", Data = result });
        }

        // POST api/gymtenant
        [HttpPost]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Create([FromBody] GymTenantDto entity)
        {
            var created = await _gymTenantService.CreateAsync(entity);
            return CreatedAtAction(nameof(GetById), new { id = created.Id },
                new { Success = true, Message = "Gym created", Data = created });
        }

        // PUT api/gymtenant/5
        [HttpPut("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Update(int id, [FromBody] GymTenantDto entity)
        {
            var updated = await _gymTenantService.UpdateAsync(id, entity);
            return updated is null
                ? NotFound(new { Success = false, Message = "Gym not found" })
                : Ok(new { Success = true, Message = "Gym updated", Data = updated });
        }

        // DELETE api/gymtenant/5
        [HttpDelete("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _gymTenantService.DeleteAsync(id);
            return deleted
                ? Ok(new { Success = true, Message = "Gym deactivated", Data = true })
                : NotFound(new { Success = false, Message = "Gym not found" });
        }
    }
}
