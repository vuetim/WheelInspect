namespace WheelInspect.Application.Exceptions;

public sealed class StaffValidationException : Exception
{
    public StaffValidationException(string message)
        : base(message)
    {
    }
}