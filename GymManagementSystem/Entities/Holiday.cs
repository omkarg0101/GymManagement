using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace GymManagementSystem.Entities;

public partial class Holiday
{
    [Key]
    public int Id { get; set; }

    public int GymTenantId { get; set; }

    [StringLength(200)]
    public string HolidayName { get; set; } = null!;

    public DateOnly HolidayDate { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [ForeignKey("GymTenantId")]
    [InverseProperty("Holidays")]
    [JsonIgnore]
    [ValidateNever]
    public virtual GymTenant GymTenant { get; set; } = null!;
}
