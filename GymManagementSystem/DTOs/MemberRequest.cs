using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.DTOs
{
    public class MemberRequest
    {
        [StringLength(200)] public string FullName { get; set; } = null!;
        [StringLength(20)] public string? Mobile { get; set; }
        public DateOnly? BirthDate { get; set; }
        [StringLength(200)] public string? Email { get; set; }
        [StringLength(500)] public string? Address { get; set; }
        [StringLength(20)] public string? Gender { get; set; }
        [StringLength(20)] public string? EmergencyMobile { get; set; }
        // Empty = keep as it was. Only the owner may change it.
        public bool? IsActive { get; set; }
    }
}
