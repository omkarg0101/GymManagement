using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.DTOs
{
    public class MemberSubscriptionDto
    {
        public int MemberId { get; set; }
        public int MembershipPlanId { get; set; }
        // Empty = today, or the day after the current membership ends.
        public DateOnly? StartDate { get; set; }
        // Charged as sent on the first membership; null on renewal.
        [Range(0, 1000000)] public decimal? JoiningFee { get; set; }
    }
}
