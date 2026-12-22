using WheelInspect.Domain.Exceptions;

namespace WheelInspect.Domain.Entities;

public sealed class Customer : Entity
{
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string FullName => $"{FirstName} {LastName}";

    public string? Email { get; private set; }
    public string? PhoneNumber { get; private set; }

    private Customer()
    {
    }

    public Customer(
        string firstName,
        string lastName,
        string? email,
        string? phoneNumber)
    {
        UpdateDetails(firstName, lastName, email, phoneNumber);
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

        FirstName = firstName.Trim();
        LastName = lastName.Trim();

        Email = string.IsNullOrWhiteSpace(email)
            ? null
            : email.Trim();

        PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber)
            ? null
            : phoneNumber.Trim();

        MarkAsUpdated();
    }
}