using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WheelInspect.Domain.Entities;

namespace WheelInspect.Infrastructure.Persistence.Configurations;

public sealed class InspectionConfiguration
    : IEntityTypeConfiguration<Inspection>
{
    public void Configure(EntityTypeBuilder<Inspection> builder)
    {
        builder.ToTable("Inspections");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasMaxLength(2000);

        builder.HasOne<Wheel>()
            .WithMany()
            .HasForeignKey(x => x.WheelId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.Status)
    .HasConversion<string>()
    .HasMaxLength(30)
    .IsRequired()
    .IsConcurrencyToken();

        builder.Property(x => x.Outcome)
            .HasConversion<string>()
            .HasMaxLength(40);
    }
}