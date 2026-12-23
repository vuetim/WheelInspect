using WheelInspect.Domain.Enums;
using WheelInspect.Domain.Exceptions;

namespace WheelInspect.Domain.Entities;

public sealed class Customer : Entity
{
    public CustomerType Type { get; private set; }

    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string FullName => $"{FirstName} {LastName}";

    public string? Email { get; private set; }
    public string? PhoneNumber { get; private set; }

    public string? CompanyName { get; private set; }
    public string? TaxNumber { get; private set; }

    public string? AddressLine { get; private set; }
    public string? City { get; private set; }
    public string? PostalCode { get; private set; }
    public string? CountryCode { get; private set; }

    private Customer()
    {
    }

    public Customer(
        string firstName,
        string lastName,
        string? email,
        string? phoneNumber,
        CustomerType type = CustomerType.Individual,
        string? companyName = null,
        string? taxNumber = null,
        string? addressLine = null,
        string? city = null,
        string? postalCode = null,
        string? countryCode = null)
    {
        UpdateDetails(firstName, lastName, email, phoneNumber);
        UpdateBusinessDetails(type, companyName, taxNumber);
        UpdateAddress(addressLine, city, postalCode, countryCode);

        UpdatedAt = null;
    }

    public void UpdateDetails(
        string firstName,
        string lastName,
        string? email,
        string? phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new DomainException("First name is required.");

        if (string.IsNullOrWhiteSpace(lastName))
            throw new DomainException("Last name is required.");

        var normalizedFirstName = Normalize(firstName, 100, "First name");
        var normalizedLastName = Normalize(lastName, 100, "Last name");
        var normalizedEmail = Normalize(email, 254, "Email");
        var normalizedPhone = Normalize(phoneNumber, 30, "Phone number");

        FirstName = normalizedFirstName!;
        LastName = normalizedLastName!;
        Email = normalizedEmail;
        PhoneNumber = normalizedPhone;

        MarkAsUpdated();
    }

    public void UpdateBusinessDetails(
        CustomerType type,
        string? companyName,
        string? taxNumber)
    {
        if (!Enum.IsDefined(type))
            throw new DomainException("Invalid customer type.");

        var normalizedCompany = Normalize(companyName, 200, "Company name");
        var normalizedTaxNumber = Normalize(taxNumber, 50, "Tax number");

        if (type == CustomerType.Business && normalizedCompany is null)
            throw new DomainException("Company name is required.");

        if (type == CustomerType.Individual &&
            (normalizedCompany is not null || normalizedTaxNumber is not null))
        {
            throw new DomainException(
                "Business details require a business customer.");
        }

        Type = type;
        CompanyName = normalizedCompany;
        TaxNumber = normalizedTaxNumber;

        MarkAsUpdated();
    }

    public void UpdateAddress(
        string? addressLine,
        string? city,
        string? postalCode,
        string? countryCode)
    {
        var normalizedAddress = Normalize(addressLine, 250, "Address");
        var normalizedCity = Normalize(city, 100, "City");
        var normalizedPostalCode = Normalize(postalCode, 20, "Postal code");
        var normalizedCountry = Normalize(countryCode, 2, "Country code")
            ?.ToUpperInvariant();

        if (normalizedCountry is not null &&
            (normalizedCountry.Length != 2 ||
             !normalizedCountry.All(char.IsAsciiLetter)))
        {
            throw new DomainException("Invalid country code.");
        }

        AddressLine = normalizedAddress;
        City = normalizedCity;
        PostalCode = normalizedPostalCode;
        CountryCode = normalizedCountry;

        MarkAsUpdated();
    }

    private static string? Normalize(
        string? value,
        int maxLength,
        string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = value.Trim();

        if (value.Length > maxLength)
            throw new DomainException($"{fieldName} is too long.");

        return value;
    }
}