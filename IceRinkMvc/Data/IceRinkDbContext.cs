using System;
using System.Collections.Generic;
using IceRinkMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace IceRinkMvc.Data;

public partial class IceRinkDbContext : DbContext
{
    public IceRinkDbContext(DbContextOptions<IceRinkDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Rental> Rentals { get; set; }

    public virtual DbSet<RentalItem> RentalItems { get; set; }

    public virtual DbSet<RentalStatusLog> RentalStatusLogs { get; set; }

    public virtual DbSet<Session> Sessions { get; set; }

    public virtual DbSet<SkateItem> SkateItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Customer__3214EC07BB13E3EA");

            entity.HasIndex(e => e.Email, "UQ__Customer__A9D1053405BC3DA6").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(120);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(80);
            entity.Property(e => e.Phone).HasMaxLength(20);
        });

        modelBuilder.Entity<Rental>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Rentals__3214EC0754090DFD");

            entity.ToTable(tb => tb.HasTrigger("trg_Rentals_StatusAudit"));

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Open");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Customer).WithMany(p => p.Rentals)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Rentals__Custome__00200768");

            entity.HasOne(d => d.Session).WithMany(p => p.Rentals)
                .HasForeignKey(d => d.SessionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Rentals__Session__01142BA1");
        });

        modelBuilder.Entity<RentalItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RentalIt__3214EC07DBFEAE2B");

            entity.HasIndex(e => new { e.RentalId, e.SkateItemId }, "UQ__RentalIt__0CF555686FF13CE1").IsUnique();

            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Rental).WithMany(p => p.RentalItems)
                .HasForeignKey(d => d.RentalId)
                .HasConstraintName("FK__RentalIte__Renta__09A971A2");

            entity.HasOne(d => d.SkateItem).WithMany(p => p.RentalItems)
                .HasForeignKey(d => d.SkateItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RentalIte__Skate__0A9D95DB");
        });

        modelBuilder.Entity<RentalStatusLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RentalSt__3214EC0731AB6E4E");

            entity.Property(e => e.ChangedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.NewStatus).HasMaxLength(20);
            entity.Property(e => e.OldStatus).HasMaxLength(20);

            entity.HasOne(d => d.Rental).WithMany(p => p.RentalStatusLogs)
                .HasForeignKey(d => d.RentalId)
                .HasConstraintName("FK__RentalSta__Renta__0F624AF8");
        });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Sessions__3214EC0727C1A523");

            entity.Property(e => e.EndTime).HasPrecision(0);
            entity.Property(e => e.StartTime).HasPrecision(0);
            entity.Property(e => e.TicketPrice).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Title).HasMaxLength(100);
        });

        modelBuilder.Entity<SkateItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SkateIte__3214EC0720610CB5");

            entity.HasIndex(e => e.Code, "UQ__SkateIte__A25C5AA72ADA6A8F").IsUnique();

            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.HourlyRate).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Size).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
