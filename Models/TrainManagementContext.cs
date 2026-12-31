using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace trainmgmt.Models;

public partial class TrainManagementContext : DbContext
{
    public TrainManagementContext(DbContextOptions<TrainManagementContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TrainDatum> TrainData { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TrainDatum>(entity =>
        {
            entity.Property(e => e.TrainNum).ValueGeneratedNever();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
