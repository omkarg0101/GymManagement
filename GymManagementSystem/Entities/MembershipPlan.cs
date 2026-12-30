using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace GymManagementSystem.Entities;

public class MembershipPlan
{
    public int Id { get; set; }

    public int GymTenantId { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [Range(1, 60)]
    public int DurationMonths { get; set; }

    [Range(0.01, 1000000)]
    public decimal Price { get; set; }

    // Charged once, on a member's first membership.
    [Range(0, 1000000)]
    public decimal JoiningFee { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedDate { get; set; }

    [JsonIgnore]
    [ValidateNever]
    public virtual GymTenant GymTenant { get; set; } = null!;
}
