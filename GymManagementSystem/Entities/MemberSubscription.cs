using System;
using System.Collections.Generic;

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

    public virtual Member Member { get; set; } = null!;
}
