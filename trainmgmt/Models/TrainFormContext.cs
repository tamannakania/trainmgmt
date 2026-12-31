using System;
using Microsoft.EntityFrameworkCore;

namespace trainmgmt.Models;

public partial class TrainFormContext : DbContext
{
    public TrainFormContext()
    {
    }

    public TrainFormContext(
        DbContextOptions<TrainFormContext> options)
        : base(options)
    {
    }

    // Connects to the passenger registration table
    public virtual DbSet<Form> Forms { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Form>(entity =>
        {
            entity.HasKey(e => e.Pnr);

            entity.ToTable("form");

            entity.Property(e => e.Pnr)
                .HasColumnName("pnr");

            entity.Property(e => e.Address)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("address");

            entity.Property(e => e.Dob)
                .HasColumnName("dob");

            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("email");

            entity.Property(e => e.Fullname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("fullname");

            entity.Property(e => e.Gender)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("gender");

            entity.Property(e => e.Meal)
                .HasColumnName("meal");

            entity.Property(e => e.Mob)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("mob");

            entity.Property(e => e.Travelclass)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("travelclass");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
