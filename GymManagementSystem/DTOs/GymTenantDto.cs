using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.DTOs
{
    public class GymTenantDto
    {
        [StringLength(200)] public string GymName { get; set; } = null!;
        [StringLength(100)] public string GymShortName { get; set; } = null!;
        [StringLength(100)] public string Username { get; set; } = null!;
        [StringLength(72, MinimumLength = 8)] public string? Password { get; set; }
        [StringLength(500)] public string? Address { get; set; }
        [StringLength(10)] public string? Mobile { get; set; }
        [StringLength(200), EmailAddress] public string? Email { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
