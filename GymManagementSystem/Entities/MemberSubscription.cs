using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace GymManagementSystem.Entities;

public partial class MemberSubscription
{
    public int Id { get; set; }

    public int MemberId { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? ModifyDate { get; set; }

    public DateOnly SubscriptionStartDate { get; set; }

    public DateOnly SubscriptionEndDate { get; set; }

    public decimal AmountPaid { get; set; }

    public decimal PendingAmount { get; set; }

    [ForeignKey("MemberId")]
    [JsonIgnore]
    [ValidateNever]
    public virtual Member Member { get; set; } = null!;
}
