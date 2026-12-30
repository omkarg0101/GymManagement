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
    public class MembersController : ControllerBase
    {
        private readonly MemberService _service;

        public MembersController(MemberService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(string? search, int page = 1, int pageSize = 50)
        {
            var (items, total) = await _service.GetAllAsync(
                search, Math.Clamp(page, 1, 100000), Math.Clamp(pageSize, 1, 200));

            return Ok(new { Success = true, Message = "Members fetched", Data = items, Total = total });
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
            => Ok(new { Success = true, Message = "Active members fetched", Data = await _service.GetActiveAsync() });

        [HttpGet("expiring")]
        public async Task<IActionResult> Expiring(int days = 7)
            => Ok(new { Success = true, Message = "Expiring members", Data = await _service.GetExpiringAsync(Math.Clamp(days, 0, 365)) });

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
            => Found(await _service.GetByIdAsync(id), "Member fetched", "Member");

        [HttpPost]
        public async Task<IActionResult> Add(MemberRequest request)
            => Ok(new { Success = true, Message = "Member added", Data = await _service.AddAsync(request) });

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, MemberRequest request)
            => Found(await _service.UpdateAsync(id, request, User.IsInRole(Roles.Owner)), "Member updated", "Member");

        [HttpDelete("{id:int}")]
        [Authorize(Roles = Roles.Owner)]
        public async Task<IActionResult> Delete(int id)
            => Deleted(await _service.DeleteAsync(id), "Member");

        // multipart form, field name "photo"
        [HttpPost("{id:int}/photo")]
        [RequestSizeLimit(3 * 1024 * 1024)]
        public async Task<IActionResult> UploadPhoto(int id, IFormFile photo)
            => await _service.SavePhotoAsync(id, photo)
                ? Ok(new { Success = true, Message = "Photo saved" })
                : NotFound(new { Success = false, Message = "Member not found" });

        [HttpGet("{id:int}/photo")]
        public async Task<IActionResult> GetPhoto(int id)
        {
            var path = await _service.GetPhotoFileAsync(id);

            if (path is null)
                return NotFound(new { Success = false, Message = "Photo not found" });

            return PhysicalFile(path, path.EndsWith(".png") ? "image/png" : "image/jpeg");
        }

        private IActionResult Found(object? data, string message, string what)
            => data is null
                ? NotFound(new { Success = false, Message = $"{what} not found" })
                : Ok(new { Success = true, Message = message, Data = data });

        private IActionResult Deleted(bool deleted, string what)
            => Found(deleted ? true : null, "Deleted successfully", what);
    }
}
