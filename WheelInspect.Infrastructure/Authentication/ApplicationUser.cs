using Microsoft.AspNetCore.Identity;

namespace WheelInspect.Infrastructure.Authentication;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;

    public bool IsActive { get; set; } = true;
    public bool MustChangePassword { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
        = DateTimeOffset.UtcNow;
}