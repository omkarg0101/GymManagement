using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.DTOs
{
    public class MemberSubscriptionUpdateDto
    {
        public int MembershipPlanId { get; set; }
        // Empty = keep the current start date.
        public DateOnly? StartDate { get; set; }
        // Empty = keep as it was. 0 removes it.
        [Range(0, 1000000)] public decimal? JoiningFee { get; set; }
    }
}
