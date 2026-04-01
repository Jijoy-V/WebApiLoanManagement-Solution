using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApiLoanManagement.Models;

public partial class LoanManagementContext : DbContext
{
    public LoanManagementContext()
    {
    }

    public LoanManagementContext(DbContextOptions<LoanManagementContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Feedback> Feedbacks { get; set; }

    public virtual DbSet<HelpRequest> HelpRequests { get; set; }

    public virtual DbSet<LoanApplication> LoanApplications { get; set; }

    public virtual DbSet<LoanAssignment> LoanAssignments { get; set; }

    public virtual DbSet<LoanOfficer> LoanOfficers { get; set; }

    public virtual DbSet<LoanType> LoanTypes { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Verification> Verifications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__Customer__A4AE64D875A9768D");

            entity.HasIndex(e => e.UserId, "UQ__Customer__1788CC4D9C095F2B").IsUnique();

            entity.HasIndex(e => e.Phone, "UQ__Customer__5C7E359E1B32A43E").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Customer__A9D10534B7067640").IsUnique();

            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Pending");

            entity.HasOne(d => d.User).WithOne(p => p.Customer)
                .HasForeignKey<Customer>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Customers__UserI__403A8C7D");
        });

        modelBuilder.Entity<Feedback>(entity =>
        {
            entity.HasKey(e => e.FeedbackId).HasName("PK__Feedback__6A4BEDD6DCD4676A");

            entity.ToTable("Feedback");

            entity.Property(e => e.Message).HasColumnType("text");

            entity.HasOne(d => d.Customer).WithMany(p => p.Feedbacks)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Feedback__Custom__5DCAEF64");
        });

        modelBuilder.Entity<HelpRequest>(entity =>
        {
            entity.HasKey(e => e.HelpId).HasName("PK__HelpRequ__90E322CE976B1C06");

            entity.Property(e => e.Issue).HasColumnType("text");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.User).WithMany(p => p.HelpRequests)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HelpReque__UserI__619B8048");
        });

        modelBuilder.Entity<LoanApplication>(entity =>
        {
            entity.HasKey(e => e.LoanId).HasName("PK__LoanAppl__4F5AD457CC121D8C");

            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.AppliedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.Customer).WithMany(p => p.LoanApplications)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LoanAppli__Custo__4D94879B");

            entity.HasOne(d => d.LoanType).WithMany(p => p.LoanApplications)
                .HasForeignKey(d => d.LoanTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LoanAppli__LoanT__4E88ABD4");
        });

        modelBuilder.Entity<LoanAssignment>(entity =>
        {
            entity.HasKey(e => e.AssignmentId).HasName("PK__LoanAssi__32499E7702B25CEE");

            entity.HasIndex(e => new { e.LoanId, e.OfficerId, e.AssignmentType }, "UQ__LoanAssi__450D26D75EA7D8AC").IsUnique();

            entity.Property(e => e.AssignedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.AssignmentType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.Loan).WithMany(p => p.LoanAssignments)
                .HasForeignKey(d => d.LoanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LoanAssig__LoanI__5535A963");

            entity.HasOne(d => d.Officer).WithMany(p => p.LoanAssignments)
                .HasForeignKey(d => d.OfficerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LoanAssig__Offic__5629CD9C");
        });

        modelBuilder.Entity<LoanOfficer>(entity =>
        {
            entity.HasKey(e => e.OfficerId).HasName("PK__LoanOffi__2E65577A7BF4B165");

            entity.HasIndex(e => e.UserId, "UQ__LoanOffi__1788CC4D1FCC3842").IsUnique();

            entity.Property(e => e.AssignedArea)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Pending");

            entity.HasOne(d => d.User).WithOne(p => p.LoanOfficer)
                .HasForeignKey<LoanOfficer>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LoanOffic__UserI__440B1D61");
        });

        modelBuilder.Entity<LoanType>(entity =>
        {
            entity.HasKey(e => e.LoanTypeId).HasName("PK__LoanType__19466BAF10D2DE43");

            entity.HasIndex(e => e.LoanName, "UQ__LoanType__9A7C710A410D4874").IsUnique();

            entity.Property(e => e.InterestRate).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.LoanName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE1A8C9C9A83");

            entity.HasIndex(e => e.RoleName, "UQ__Roles__8A2B61602CD68D7D").IsUnique();

            entity.Property(e => e.RoleName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C18BF361F");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E41ED2E7EA").IsUnique();

            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Users__RoleId__3A81B327");
        });

        modelBuilder.Entity<Verification>(entity =>
        {
            entity.HasKey(e => e.VerificationId).HasName("PK__Verifica__306D49079D3BCDB1");

            entity.Property(e => e.Remarks)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.Assignment).WithMany(p => p.Verifications)
                .HasForeignKey(d => d.AssignmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Verificat__Assig__59FA5E80");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
