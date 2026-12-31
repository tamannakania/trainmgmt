using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace trainmgmt.Models;

public partial class TrainManagementContext : DbContext
{
    public TrainManagementContext()
    {
    }

    public TrainManagementContext(DbContextOptions<TrainManagementContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TrainDatum> TrainData { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=trains;Integrated Security=True;TrustServerCertificate=True");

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
