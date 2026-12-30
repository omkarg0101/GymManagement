using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.DTOs
{
    public class GymSubscriptionRequest
    {
        public int GymTenantId { get; set; }
        public DateOnly SubscriptionStartDate { get; set; }
        public DateOnly SubscriptionEndDate { get; set; }
        [StringLength(100)] public string? PlanType { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalAmountPaid { get; set; }
        public bool IsActive { get; set; }
    }
}
