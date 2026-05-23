using GymManagementSystem.Entities;
using GymManagementSystem.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GymTenantController : ControllerBase
    {
        private readonly IGymTenantService _gymTenantService;

        public GymTenantController(IGymTenantService gymTenantService)
        {
            _gymTenantService = gymTenantService;
        }

        // GET api/gymtenant
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<GymTenant>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
            => Ok(await _gymTenantService.GetAllAsync());

        // GET api/gymtenant/active
        [HttpGet("active")]
        [ProducesResponseType(typeof(IEnumerable<GymTenant>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetActive()
            => Ok(await _gymTenantService.GetActiveTenantsAsync());

        // GET api/gymtenant/5
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(GymTenant), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _gymTenantService.GetByIdAsync(id);
            return result is null ? NotFound() : Ok(result);
        }

        // POST api/gymtenant
        [HttpPost]
        [ProducesResponseType(typeof(GymTenant), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] GymTenant entity)
        {
            try
            {
                var created = await _gymTenantService.CreateAsync(entity);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT api/gymtenant/5
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(GymTenant), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(int id, [FromBody] GymTenant entity)
        {
            try
            {
                var updated = await _gymTenantService.UpdateAsync(id, entity);
                return updated is null ? NotFound() : Ok(updated);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE api/gymtenant/5
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _gymTenantService.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
