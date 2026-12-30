using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.DTOs
{
    public class ChangePasswordDto
    {
        public string CurrentPassword { get; set; } = null!;
        [StringLength(72, MinimumLength = 8)] public string NewPassword { get; set; } = null!;
    }
}
