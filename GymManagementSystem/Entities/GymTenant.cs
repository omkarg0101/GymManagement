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

    [Column(TypeName = "datetime")]
    public DateTime? SubscriptionEndDate { get; set; }

    [StringLength(100)]
    public string Username { get; set; } = null!;

    [StringLength(500)]
    public string Password { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? ModifyDate { get; set; }

    [StringLength(10)]
    public string? Mobile { get; set; }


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
    [ValidateNever]
    public virtual ICollection<GymTenantsSubscription> GymTenantsSubscriptions { get; set; } = new List<GymTenantsSubscription>();
}
