using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.DTOs
{
    public class StaffDto
    {
        [StringLength(100)] public string Username { get; set; } = null!;
        // Required when creating; on update, set it to reset the password.
        [StringLength(72, MinimumLength = 8)] public string? Password { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
