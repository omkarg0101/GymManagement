using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Entities;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<GymSubscription> GymSubscriptions { get; set; }

    public virtual DbSet<GymTenant> GymTenants { get; set; }

    public virtual DbSet<GymTenantsSubscription> GymTenantsSubscriptions { get; set; }

    public virtual DbSet<Holiday> Holidays { get; set; }

    public virtual DbSet<Member> Members { get; set; }

    public virtual DbSet<MemberSubscription> MemberSubscriptions { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<WhatsAppLog> WhatsAppLogs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer();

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
            entity.Property(e => e.Password).HasMaxLength(500);
            entity.Property(e => e.SubscriptionEndDate).HasColumnType("datetime");
            entity.Property(e => e.Username).HasMaxLength(100);
        });

        modelBuilder.Entity<GymTenantsSubscription>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GymTenan__3214EC07D200F54D");

            entity.ToTable("GymTenantsSubscription");

            entity.Property(e => e.AmountPaid).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.GymTenantId).HasColumnName("GymTenant_Id");
            entity.Property(e => e.ModifyDate).HasColumnType("datetime");
            entity.Property(e => e.PendingAmount).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.GymTenant).WithMany(p => p.GymTenantsSubscriptions)
                .HasForeignKey(d => d.GymTenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GymTenantsSubscription_GymTenants");
        });

        modelBuilder.Entity<Holiday>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Holidays__3214EC07F6FF1B2F");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.HolidayName).HasMaxLength(200);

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
            entity.Property(e => e.SubscriptionEndDate).HasColumnType("datetime");

            entity.HasOne(d => d.GymTenant).WithMany(p => p.Members)
                .HasForeignKey(d => d.GymTenantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Members_GymTenants");
        });

        modelBuilder.Entity<MemberSubscription>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__MemberSu__3214EC073F710275");

            entity.ToTable("MemberSubscription");

            entity.Property(e => e.AmountPaid).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.MemberId).HasColumnName("Member_Id");
            entity.Property(e => e.ModifyDate).HasColumnType("datetime");
            entity.Property(e => e.PendingAmount).HasColumnType("decimal(10, 2)");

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

            entity.HasOne(d => d.Member).WithMany(p => p.Payments)
                .HasForeignKey(d => d.MemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payments_Members");
        });
       

        modelBuilder.Entity<WhatsAppLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__WhatsApp__3214EC07A5384C5B");

            entity.Property(e => e.MobileNumber).HasMaxLength(20);
            entity.Property(e => e.SentDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
