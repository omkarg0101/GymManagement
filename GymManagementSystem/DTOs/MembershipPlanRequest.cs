using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.DTOs
{
    public class MembershipPlanRequest
    {
        [StringLength(100)] public string Name { get; set; } = null!;
        [Range(1, 60)] public int DurationMonths { get; set; }
        [Range(0.01, 1000000)] public decimal Price { get; set; }
        [Range(0, 1000000)] public decimal JoiningFee { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
