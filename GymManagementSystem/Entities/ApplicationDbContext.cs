using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Entities;

public partial class ApplicationDbContext : DbContext
{
    private readonly IHttpContextAccessor? _http;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IHttpContextAccessor? http = null)
        : base(options)
    {
        _http = http;
    }

    // The logged-in user's gym. 0 matches no rows, so a request without a gym sees nothing.
    public int CurrentGymId
        => ActingGymId ?? (int.TryParse(_http?.HttpContext?.User.FindFirst("GymTenantId")?.Value, out var id) ? id : 0);

    // Set only by background work, which has no logged-in user.
    public int? ActingGymId { get; set; }

    public virtual DbSet<Attendance> Attendances { get; set; }

    public virtual DbSet<GymUser> GymUsers { get; set; }

    public virtual DbSet<GymSubscription> GymSubscriptions { get; set; }

    public virtual DbSet<GymTenant> GymTenants { get; set; }

    public virtual DbSet<MembershipPlan> MembershipPlans { get; set; }

    public virtual DbSet<Holiday> Holidays { get; set; }

    public virtual DbSet<Member> Members { get; set; }

    public virtual DbSet<MemberSubscription> MemberSubscriptions { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<WhatsAppLog> WhatsAppLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GymSubscription>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GymSubsc__3214EC07AE942DD5");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PlanType).HasMaxLength(100);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalAmountPaid).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.GymTenant).WithMany(p => p.GymSubscriptions)
                .HasForeignKey(d => d.GymTenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GymSubscriptions_GymTenants");
        });

        modelBuilder.Entity<GymTenant>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GymTenan__3214EC07D8D64828");

            entity.HasIndex(e => e.GymShortName, "UQ__GymTenan__CCF457BA60876C03").IsUnique();

            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.GymName).HasMaxLength(200);
            entity.Property(e => e.GymShortName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Mobile).HasMaxLength(10);
            entity.Property(e => e.ModifyDate).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.ReminderDays).HasMaxLength(30);
        });

        modelBuilder.Entity<Holiday>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Holidays__3214EC07F6FF1B2F");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.HolidayName).HasMaxLength(200);
            entity.HasIndex(e => new { e.GymTenantId, e.HolidayDate }).IsUnique();

            entity.HasOne(d => d.GymTenant).WithMany(p => p.Holidays)
                .HasForeignKey(d => d.GymTenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Holidays_GymTenants");
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Members__3214EC078145FAF6");

            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.FullName).HasMaxLength(200);
            entity.Property(e => e.Gender).HasMaxLength(20);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Mobile).HasMaxLength(20);
            entity.Property(e => e.ModifyDate).HasColumnType("datetime");
            entity.Property(e => e.PhotoPath).HasMaxLength(500);
            entity.Property(e => e.EmergencyMobile).HasMaxLength(20);

            entity.HasOne(d => d.GymTenant).WithMany(p => p.Members)
                .HasForeignKey(d => d.GymTenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Members_GymTenants");
        });

        modelBuilder.Entity<MembershipPlan>(entity =>
        {
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.JoiningFee).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.HasIndex(e => new { e.GymTenantId, e.Name }).IsUnique();

            entity.HasOne(d => d.GymTenant).WithMany(p => p.MembershipPlans)
                .HasForeignKey(d => d.GymTenantId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<MemberSubscription>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__MemberSu__3214EC073F710275");

            entity.ToTable("MemberSubscription");

            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.JoiningFee).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.MemberId).HasColumnName("Member_Id");
            entity.Property(e => e.ModifyDate).HasColumnType("datetime");

            entity.HasOne(d => d.MembershipPlan).WithMany()
                .HasForeignKey(d => d.MembershipPlanId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Member).WithMany(p => p.MemberSubscriptions)
                .HasForeignKey(d => d.MemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MemberSubscription_Member");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Payments__3214EC0783D9A875");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.PaymentDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PaymentMode).HasMaxLength(50);

            entity.HasOne(d => d.MemberSubscription).WithMany(p => p.Payments)
                .HasForeignKey(d => d.MemberSubscriptionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payments_MemberSubscription");
        });
       

        modelBuilder.Entity<WhatsAppLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__WhatsApp__3214EC07A5384C5B");

            entity.Property(e => e.MobileNumber).HasMaxLength(20);
            entity.Property(e => e.SentDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne<GymTenant>().WithMany()
                .HasForeignKey(e => e.GymTenantId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            entity.HasOne<Member>().WithMany()
                .HasForeignKey(e => e.MemberId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<GymUser>(entity =>
        {
            entity.Property(e => e.Username).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(500);
            entity.Property(e => e.Role).HasMaxLength(20);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.HasIndex(e => new { e.GymTenantId, e.Username }).IsUnique();

            entity.HasOne(d => d.GymTenant).WithMany()
                .HasForeignKey(d => d.GymTenantId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.Property(e => e.CheckInUtc)
                .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
            entity.HasIndex(e => new { e.MemberId, e.CheckInUtc });
            entity.HasIndex(e => e.CheckInUtc);

            entity.HasOne(d => d.Member).WithMany()
                .HasForeignKey(d => d.MemberId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        // Gym data is scoped here, once. Gyms, their users and their subscriptions are not filtered:
        // the platform admin and sign-in read those.
        modelBuilder.Entity<Member>().HasQueryFilter(e => e.GymTenantId == CurrentGymId);
        modelBuilder.Entity<MembershipPlan>().HasQueryFilter(e => e.GymTenantId == CurrentGymId);
        modelBuilder.Entity<Holiday>().HasQueryFilter(e => e.GymTenantId == CurrentGymId);
        modelBuilder.Entity<WhatsAppLog>().HasQueryFilter(e => e.GymTenantId == CurrentGymId);
        modelBuilder.Entity<MemberSubscription>().HasQueryFilter(e => e.Member.GymTenantId == CurrentGymId);
        modelBuilder.Entity<Payment>().HasQueryFilter(e => e.MemberSubscription.Member.GymTenantId == CurrentGymId);
        modelBuilder.Entity<Attendance>().HasQueryFilter(e => e.Member.GymTenantId == CurrentGymId);

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
