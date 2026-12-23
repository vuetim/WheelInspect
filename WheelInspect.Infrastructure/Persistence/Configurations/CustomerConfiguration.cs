using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WheelInspect.Domain.Entities;
using WheelInspect.Domain.Enums;

namespace WheelInspect.Infrastructure.Persistence.Configurations;

public sealed class CustomerConfiguration
    : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Email)
            .HasMaxLength(254);

        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(30);

        builder.Ignore(x => x.FullName);
        builder.Property(x => x.Type)
    .HasDefaultValue(CustomerType.Individual);

        builder.Property(x => x.CompanyName).HasMaxLength(200);
        builder.Property(x => x.TaxNumber).HasMaxLength(50);
        builder.Property(x => x.AddressLine).HasMaxLength(250);
        builder.Property(x => x.City).HasMaxLength(100);
        builder.Property(x => x.PostalCode).HasMaxLength(20);
        builder.Property(x => x.CountryCode).HasMaxLength(2);
    }
}