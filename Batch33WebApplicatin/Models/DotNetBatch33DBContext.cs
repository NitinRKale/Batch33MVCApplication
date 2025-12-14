using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Batch33WebApplicatin.Models;

public partial class DotNetBatch33DBContext : IdentityDbContext<ApplicationUser>
{
    public DotNetBatch33DBContext()
    {
    }

    public DotNetBatch33DBContext(DbContextOptions<DotNetBatch33DBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CountryMaster> CountryMasters { get; set; }

    public virtual DbSet<StateMaster> StateMasters { get; set; }

    public virtual DbSet<CityMaster> CityMasters { get; set; }

    public virtual DbSet<DepartmentMaster> DepartmentMasters { get; set; }

    public virtual DbSet<DesignationMaster> DesignationMasters { get; set; }

    public virtual DbSet<EmployeeMaster> EmployeeMasters { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CountryMaster>(entity =>
        {
            entity.HasKey(e => e.CountryId).HasName("PK__CountryM__10D1609F1F13A47E");

            entity.ToTable("CountryMaster");

            entity.Property(e => e.CountryName).HasMaxLength(100);
        });

        modelBuilder.Entity<StateMaster>(entity =>
        {
            entity.HasKey(e => e.StateId).HasName("PK__StateMas__C3BA3B3A0821DAE6");

            entity.ToTable("StateMaster");

            entity.Property(e => e.StateName).HasMaxLength(100);
        });

        modelBuilder.Entity<CityMaster>(entity =>
        {
            entity.HasKey(e => e.CityId).HasName("PK__CityMast__F2D21B7638BBB5DC");

            entity.ToTable("CityMaster");

            entity.Property(e => e.CityName).HasMaxLength(100);
        });        

        modelBuilder.Entity<DepartmentMaster>(entity =>
        {
            entity.HasKey(e => e.DepartmentId).HasName("PK_DepartmentMaster_DepartmentId");

            entity.ToTable("DepartmentMaster", tb => tb.HasTrigger("trg_DepartmentMaster_After_Insert"));

            entity.HasIndex(e => e.DepartmentName, "UQ__Departme__D949CC3428779A4D").IsUnique();

            entity.Property(e => e.DepartmentName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DesignationMaster>(entity =>
        {
            entity.HasKey(e => e.DesignationId).HasName("PK_DesignationMaster_DesignationId");

            entity.ToTable("DesignationMaster");

            entity.HasIndex(e => e.DesignationName, "UQ__Designat__372CDC23C5F83590").IsUnique();

            entity.Property(e => e.DesignationName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<EmployeeMaster>(entity =>
            {
                entity.HasKey(e => e.EmployeeId).HasName("PK_EmployeeMaster_EmployeeId");

                entity.ToTable("EmployeeMaster");

                entity.HasIndex(e => e.EmailId, "UQ__Employee__7ED91ACE32D9D315").IsUnique();

                entity.Property(e => e.EmailId)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.EmpAddress)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.EmpCity)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.EmpGrade)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();
                entity.Property(e => e.EmpQualification)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.EmpSalary).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.EmpStatus).HasDefaultValue(true);
                entity.Property(e => e.FirstName)
                    .HasMaxLength(20)
                    .IsUnicode(false);
                entity.Property(e => e.HireDate).HasDefaultValueSql("(getdate())");
                entity.Property(e => e.LastName)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                // Configure foreign key -> DepartmentMaster
                entity.HasOne(e => e.Department)
                    .WithMany()
                    .HasForeignKey(e => e.DepartmentId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EmployeeMaster_DepartmentMaster");

                // Configure foreign key -> DesignationMaster
                entity.HasOne(e => e.Designation)
                    .WithMany()
                    .HasForeignKey(e => e.DesignationId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EmployeeMaster_DesignationMaster");
            });    

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
