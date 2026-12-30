using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Entities;

public partial class Member
{
    [Key]
    public int Id { get; set; }

    public int GymTenantId { get; set; }

    [StringLength(200)]
    public string FullName { get; set; } = null!;

    [StringLength(20)]
    public string? Mobile { get; set; }

    public DateOnly? BirthDate { get; set; }

    [StringLength(500)]
    [JsonIgnore]
    public string? PhotoPath { get; set; }

    public bool HasPhoto => PhotoPath != null;

    // The membership that runs longest, queued renewals included. Load MemberSubscriptions with MembershipPlan.
    private MemberSubscription? Latest => MemberSubscriptions.MaxBy(s => s.SubscriptionEndDate);

    public int? MembershipId => Latest?.Id;

    public string? PlanName => Latest?.PlanName;

    public DateOnly? ExpiryDate => Latest?.SubscriptionEndDate;

    [StringLength(200)]
    public string? Email { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }

    [StringLength(20)]
    public string? Gender { get; set; }

    [StringLength(20)]
    public string? EmergencyMobile { get; set; }

    public bool IsActive { get; set; } = true;

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ModifyDate { get; set; }

    [ForeignKey("GymTenantId")]
    [InverseProperty("Members")]
    [JsonIgnore]
    [ValidateNever]
    public virtual GymTenant GymTenant { get; set; } = null!;

    [JsonIgnore]
    [ValidateNever]
    public virtual ICollection<MemberSubscription> MemberSubscriptions { get; set; } = new List<MemberSubscription>();
}
