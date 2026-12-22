using Microsoft.EntityFrameworkCore;
using WheelInspect.Domain.Entities;
using WheelInspect.Application.Interfaces;
namespace WheelInspect.Infrastructure.Persistence;

public sealed class WheelInspectDbContext : DbContext, IUnitOfWork
{
    public WheelInspectDbContext(
        DbContextOptions<WheelInspectDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Wheel> Wheels => Set<Wheel>();
    public DbSet<Inspection> Inspections => Set<Inspection>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(WheelInspectDbContext).Assembly);
    }
}