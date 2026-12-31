using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace GymManagementSystem.Entities;

[Index("GymShortName", Name = "UQ__GymTenan__CCF457BA60876C03", IsUnique = true)]
public partial class GymTenant
{
    [Key]
    public int Id { get; set; }

    [StringLength(200)]
    public string GymName { get; set; } = null!;

    [StringLength(100)]
    public string GymShortName { get; set; } = null!;

    [StringLength(500)]
    public string? Address { get; set; }

    public bool IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    // Filled by GymTenantService from GymUsers.
    [NotMapped]
    public string? OwnerUsername { get; set; }

    [StringLength(200)]
    public string? Email { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ModifyDate { get; set; }

    [StringLength(10)]
    public string? Mobile { get; set; }

    // Days before expiry to text members, such as "3,7". Empty = automatic reminders off.
    [StringLength(30)]
    [JsonIgnore]
    public string? ReminderDays { get; set; }


    [InverseProperty("GymTenant")]
    [JsonIgnore]
    public virtual ICollection<GymSubscription> GymSubscriptions { get; set; } = new List<GymSubscription>();

    [InverseProperty("GymTenant")]
    [JsonIgnore]
    public virtual ICollection<Holiday> Holidays { get; set; } = new List<Holiday>();

    [InverseProperty("GymTenant")]
    [JsonIgnore]
    public virtual ICollection<Member> Members { get; set; } = new List<Member>();
    [JsonIgnore]
    public virtual ICollection<MembershipPlan> MembershipPlans { get; set; } = new List<MembershipPlan>();
}
