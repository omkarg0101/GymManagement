using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Entities;

public partial class Payment
{
    [Key]
    public int Id { get; set; }

    public int MemberSubscriptionId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime PaymentDate { get; set; }

    [StringLength(50)]
    public string? PaymentMode { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    // For responses. Load MemberSubscription with Member and MembershipPlan.
    public int? MemberId => MemberSubscription?.MemberId;

    public string? MemberName => MemberSubscription?.MemberName;

    public string? PlanName => MemberSubscription?.PlanName;

    [JsonIgnore]
    [ValidateNever]
    public virtual MemberSubscription MemberSubscription { get; set; } = null!;
}
