using WheelInspect.Application.DTOs.Staff;
using WheelInspect.Application.Interfaces;

namespace WheelInspect.Application.Features.Staff.Commands;

public sealed class ResetStaffPasswordCommandHandler(
    IStaffManagementService service)
{
    public Task HandleAsync(
        Guid id,
        ResetStaffPasswordRequest request,
        CancellationToken cancellationToken)
    {
        return service.ResetPasswordAsync(
            id, request, cancellationToken);
    }
}