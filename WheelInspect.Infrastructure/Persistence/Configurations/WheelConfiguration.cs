using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WheelInspect.Domain.Entities;

namespace WheelInspect.Infrastructure.Persistence.Configurations;

public sealed class WheelConfiguration
    : IEntityTypeConfiguration<Wheel>
{
    public void Configure(EntityTypeBuilder<Wheel> builder)
    {
        builder.ToTable("Wheels");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Reference)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasOne<Vehicle>()
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.SerialNumber).HasMaxLength(100);
        builder.Property(x => x.TireBrand).HasMaxLength(100);
        builder.Property(x => x.TireModel).HasMaxLength(100);
        builder.Property(x => x.LoadIndex).HasMaxLength(15);
        builder.Property(x => x.SpeedRating).HasMaxLength(5);
        builder.Property(x => x.DotCode).HasMaxLength(40);
        builder.Property(x => x.StorageLocation).HasMaxLength(100);

        builder.Property(x => x.RimDiameterInches)
            .HasPrecision(3, 1);

        builder.HasIndex(x => x.Reference);
    }
}