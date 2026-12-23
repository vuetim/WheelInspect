using Microsoft.EntityFrameworkCore;
using WheelInspect.Domain.Entities;
using WheelInspect.Application.Interfaces;
namespace WheelInspect.Infrastructure.Persistence;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using WheelInspect.Infrastructure.Authentication;

public sealed class WheelInspectDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>,
      IUnitOfWork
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
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(WheelInspectDbContext).Assembly);
    }
}