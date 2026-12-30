using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace GymManagementSystem.Entities;

public partial class GymSubscription
{
    [Key]
    public int Id { get; set; }

    public int GymTenantId { get; set; }

    public DateOnly SubscriptionStartDate { get; set; }

    public DateOnly SubscriptionEndDate { get; set; }

    [StringLength(100)]
    public string? PlanType { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalAmountPaid { get; set; }

    public bool IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    public string? GymName => GymTenant?.GymName;

    [ForeignKey("GymTenantId")]
    [InverseProperty("GymSubscriptions")]
    [JsonIgnore]
    [ValidateNever]
    public virtual GymTenant GymTenant { get; set; } = null!;
}
