using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Text.Json.Serialization;

namespace GymManagementSystem.Entities;

public partial class MemberSubscription
{
    public int Id { get; set; }

    public int MemberId { get; set; }

    public int MembershipPlanId { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? ModifyDate { get; set; }

    public DateOnly SubscriptionStartDate { get; set; }

    public DateOnly SubscriptionEndDate { get; set; }

    // The latest freeze, both days included. FrozenDays counts every freeze and is already in the end date.
    public DateOnly? FrozenFrom { get; set; }

    public DateOnly? FrozenTo { get; set; }

    public int FrozenDays { get; set; }

    // Names for responses. Load Member and MembershipPlan before reading these.
    public string? MemberName => Member?.FullName;

    public string? PlanName => MembershipPlan?.Name;

    // Copied from the plan at purchase, so later price changes keep old bills.
    public decimal Price { get; set; }

    // Zero on renewals and when the owner waived it.
    public decimal JoiningFee { get; set; }

    public decimal TotalAmount => Price + JoiningFee;

    // Not stored. Load Payments before reading these.
    public decimal AmountPaid => Payments.Sum(p => p.Amount);

    [JsonIgnore]
    [ValidateNever]
    public virtual Member Member { get; set; } = null!;

    [JsonIgnore]
    [ValidateNever]
    public virtual MembershipPlan MembershipPlan { get; set; } = null!;

    [JsonIgnore]
    [ValidateNever]
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
