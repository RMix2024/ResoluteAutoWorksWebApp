using Microsoft.EntityFrameworkCore;
using ResoluteAutoWorks.Models;

namespace ResoluteAutoWorks.Data;

public class AppDbContext : DbContext
    {
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<QuoteRequest> QuoteRequests => Set<QuoteRequest>();
    public DbSet<Part> Parts => Set<Part>();

    public DbSet<PartPhoto> PartPhotos => Set<PartPhoto>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Package> Packages => Set<Package>();
    public DbSet<ServiceOrder> ServiceOrders => Set<ServiceOrder>();
    public DbSet<ServiceOrderItem> ServiceOrderItems => Set<ServiceOrderItem>();
    public DbSet<ResoluteAutoWorks.Models.VehiclePhoto> VehiclePhotos => Set<ResoluteAutoWorks.Models.VehiclePhoto>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        base.OnModelCreating(modelBuilder);

        // Money precision for SQL Server
        modelBuilder.Entity<Part>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Package>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Vehicle>()
            .Property(v => v.AskingPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ServiceOrder>()
            .Property(o => o.LaborTotal)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ServiceOrder>()
            .Property(o => o.PartsTotal)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ServiceOrder>()
            .Property(o => o.GrandTotal)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ServiceOrderItem>()
            .Property(i => i.UnitPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ServiceOrderItem>()
            .Property(i => i.LineTotal)
            .HasPrecision(18, 2);

        // VIN must be unique
        modelBuilder.Entity<Vehicle>()
            .HasIndex(v => v.Vin)
            .IsUnique();

        modelBuilder.Entity<ResoluteAutoWorks.Models.VehiclePhoto>()
    .HasOne(p => p.Vehicle)
    .WithMany(v => v.Photos)
    .HasForeignKey(p => p.VehicleId)
    .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Part>()
    .HasMany(p => p.Photos)
    .WithOne(pp => pp.Part)
    .HasForeignKey(pp => pp.PartId)
    .OnDelete(DeleteBehavior.Cascade);

        }
    }
