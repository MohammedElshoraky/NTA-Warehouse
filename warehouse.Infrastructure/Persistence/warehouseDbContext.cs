using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using warehouse.Domain.Entities;




namespace warehouse.Infrastructure.Persistence;

public partial class warehouseDbContext : DbContext
{
    public warehouseDbContext()
    {
    }

    public warehouseDbContext(DbContextOptions<warehouseDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Building> Buildings { get; set; }

    public virtual DbSet<Domain.Entities.Employee> Employees { get; set; }

    public virtual DbSet<FloorNumber> FloorNumbers { get; set; }

    public virtual DbSet<Item> Items { get; set; }

    public virtual DbSet<ItemCategory> ItemCategories { get; set; }

    public virtual DbSet<Place> Places { get; set; }

    public virtual DbSet<PlaceType> PlaceTypes { get; set; }

    public virtual DbSet<StockMovement> StockMovements { get; set; }

    public virtual DbSet<StockMovementLine> StockMovementLines { get; set; }

    public virtual DbSet<StockMovementType> StockMovementTypes { get; set; }

    public virtual DbSet<Unit> Units { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<WarehouseEntity> WarehouseEntities { get; set; }

    public virtual DbSet<Wing> Wings { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Item>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("datetime('now')");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Category).WithMany(p => p.Items)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Items_Category");

            entity.HasOne(d => d.Unit).WithMany(p => p.Items)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Items_Unit");
        });

        modelBuilder.Entity<ItemCategory>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<StockMovement>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("datetime('now')");
            entity.Property(e => e.MovementDate).HasDefaultValueSql("datetime('now')");

            entity.HasOne(d => d.FromWarehouse).WithMany(p => p.StockMovementFromWarehouses).HasConstraintName("FK_StockMovements_FromWarehouse");

            entity.HasOne(d => d.MovementType).WithMany(p => p.StockMovements)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockMovements_Type");

            entity.HasOne(d => d.ToWarehouse).WithMany(p => p.StockMovementToWarehouses).HasConstraintName("FK_StockMovements_ToWarehouse");
        });

        modelBuilder.Entity<StockMovementLine>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(d => d.Item).WithMany(p => p.StockMovementLines)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockMovementLines_Item");

            entity.HasOne(d => d.StockMovement).WithMany(p => p.StockMovementLines).HasConstraintName("FK_StockMovementLines_Movement");

            entity.HasOne(d => d.Unit).WithMany(p => p.StockMovementLines)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockMovementLines_Unit");
        });

        modelBuilder.Entity<StockMovementType>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<Unit>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<WarehouseEntity>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
