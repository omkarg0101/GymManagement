using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.DTOs
{
    public class PaymentRequest
    {
        // Ignored on update: a payment never moves to another membership.
        public int MemberSubscriptionId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        [StringLength(50)] public string? PaymentMode { get; set; }
        [StringLength(500)] public string? Notes { get; set; }
    }
}
