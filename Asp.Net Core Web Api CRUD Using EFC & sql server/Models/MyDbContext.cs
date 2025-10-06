using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Asp.Net_Core_Web_Api_CRUD_Using_EFC___sql_server.Models;

public partial class MyDbContext : DbContext
{
    public MyDbContext()
    {
    }

    public MyDbContext(DbContextOptions<MyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmployeeDetail> EmployeeDetails { get; set; }

    public virtual DbSet<Managesr> Managesrs { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {

        }
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasIndex(e => e.ManagerId, "IX_Employees_managerId");

            entity.Property(e => e.ManagerId).HasColumnName("managerId");

            entity.HasOne(d => d.Manager).WithMany(p => p.Employees).HasForeignKey(d => d.ManagerId);
        });

        modelBuilder.Entity<EmployeeDetail>(entity =>
        {
            entity.HasIndex(e => e.EmployeeId, "IX_EmployeeDetails_EmployeeId").IsUnique();

            entity.HasOne(d => d.Employee).WithOne(p => p.EmployeeDetail).HasForeignKey<EmployeeDetail>(d => d.EmployeeId);
        });

        modelBuilder.Entity<Managesr>(entity =>
        {
            entity.HasKey(e => e.ManagerId);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Students__3214EC07525E93EB");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.FatherName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.StudentGender)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.StudentName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
