using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace VehicleInsuranceApp.Models;

public partial class VehicleInsuranceAppContext : DbContext
{
    public VehicleInsuranceAppContext()
    {
    }

    public VehicleInsuranceAppContext(DbContextOptions<VehicleInsuranceAppContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Billing> Billings { get; set; }

    public virtual DbSet<Claim> Claims { get; set; }

    public virtual DbSet<CompanyExpense> CompanyExpenses { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Estimate> Estimates { get; set; }

    public virtual DbSet<Policy> Policies { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Vehicle> Vehicles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-H7HAKL3;Database=VehicleInsuranceApp;Trusted_Connection=True;Encrypt=False;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Billing>(entity =>
        {
            entity.HasKey(e => e.BillNo).HasName("PK__Billing__11F2841990C11182");

            entity.ToTable("Billing");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CustomerAddProve).HasMaxLength(100);
            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.VehicleBodyNumber).HasMaxLength(100);
            entity.Property(e => e.VehicleEngineNumber).HasMaxLength(100);
            entity.Property(e => e.VehicleModel).HasMaxLength(100);
            entity.Property(e => e.VehicleName).HasMaxLength(100);
            entity.Property(e => e.VehicleRate).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Customer).WithMany(p => p.Billings)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__Billing__Custome__412EB0B6");

            entity.HasOne(d => d.PolicyNumberNavigation).WithMany(p => p.Billings)
                .HasForeignKey(d => d.PolicyNumber)
                .HasConstraintName("FK__Billing__PolicyN__4222D4EF");
        });

        modelBuilder.Entity<Claim>(entity =>
        {
            entity.HasKey(e => e.ClaimNumber).HasName("PK__Claims__B7BA929DC87BBC6E");

            entity.Property(e => e.ClaimableAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.InsuredAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PlaceOfAccident).HasMaxLength(200);

            entity.HasOne(d => d.PolicyNumberNavigation).WithMany(p => p.Claims)
                .HasForeignKey(d => d.PolicyNumber)
                .HasConstraintName("FK__Claims__PolicyNu__46E78A0C");
        });

        modelBuilder.Entity<CompanyExpense>(entity =>
        {
            entity.HasKey(e => e.ExpenseId).HasName("PK__CompanyE__1445CFF380465E36");

            entity.Property(e => e.ExpenseId).HasColumnName("ExpenseID");
            entity.Property(e => e.ExpenseAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ExpenseType).HasMaxLength(100);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__Customer__A4AE64B865FD8210");

            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.CustomerAdd).HasMaxLength(255);
            entity.Property(e => e.CustomerName).HasMaxLength(100);
        });

        modelBuilder.Entity<Estimate>(entity =>
        {
            entity.HasKey(e => e.EstimateNumber).HasName("PK__Estimate__0B3C0391CC125949");

            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.VehicleModel).HasMaxLength(100);
            entity.Property(e => e.VehicleName).HasMaxLength(100);
            entity.Property(e => e.VehiclePolicyType).HasMaxLength(100);
            entity.Property(e => e.VehicleRate).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.VehicleWarranty).HasMaxLength(100);

            entity.HasOne(d => d.Customer).WithMany(p => p.Estimates)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__Estimates__Custo__3B75D760");
        });

        modelBuilder.Entity<Policy>(entity =>
        {
            entity.HasKey(e => e.PolicyNumber).HasName("PK__Policies__46DA0156C4A0EC98");

            entity.Property(e => e.CustomerAdd).HasMaxLength(255);
            entity.Property(e => e.CustomerAddProve).HasMaxLength(100);
            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.VehicleBodyNumber).HasMaxLength(100);
            entity.Property(e => e.VehicleEngineNumber).HasMaxLength(100);
            entity.Property(e => e.VehicleModel).HasMaxLength(100);
            entity.Property(e => e.VehicleName).HasMaxLength(100);
            entity.Property(e => e.VehicleNumber).HasMaxLength(50);
            entity.Property(e => e.VehicleRate).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.VehicleVersion).HasMaxLength(50);
            entity.Property(e => e.VehicleWarranty).HasMaxLength(100);

            entity.HasOne(d => d.Customer).WithMany(p => p.Policies)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__Policies__Custom__3E52440B");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCACBE21C814");

            entity.HasIndex(e => e.UserName, "UQ__Users__C9F2845678494F46").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.Role).HasMaxLength(50);
            entity.Property(e => e.UserName).HasMaxLength(100);
        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasKey(e => e.VehicleId).HasName("PK__Vehicles__476B54B20A26AE7D");

            entity.Property(e => e.VehicleId).HasColumnName("VehicleID");
            entity.Property(e => e.VehicleBodyNumber).HasMaxLength(100);
            entity.Property(e => e.VehicleEngineNumber).HasMaxLength(100);
            entity.Property(e => e.VehicleModel).HasMaxLength(100);
            entity.Property(e => e.VehicleName).HasMaxLength(100);
            entity.Property(e => e.VehicleNumber).HasMaxLength(50);
            entity.Property(e => e.VehicleOwnerName).HasMaxLength(100);
            entity.Property(e => e.VehicleRate).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.VehicleVersion).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
