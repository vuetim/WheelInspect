using System.ComponentModel.DataAnnotations;

namespace WheelInspect.Application.DTOs.Staff;

public sealed record ResetStaffPasswordRequest(
    [Required, MinLength(12), MaxLength(256)]
    string TemporaryPassword
);