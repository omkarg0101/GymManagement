using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Entities;

public partial class WhatsAppLog
{
    [Key]
    public int Id { get; set; }

    public int GymTenantId { get; set; }

    public int? MemberId { get; set; }

    [StringLength(20)]
    public string MobileNumber { get; set; } = null!;

    public string MessageBody { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime SentDate { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    public string? ErrorMessage { get; set; }
}
