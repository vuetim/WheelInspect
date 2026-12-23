using WheelInspect.Application.Interfaces;

namespace WheelInspect.Application.Features.Staff.Commands;

public sealed class DeactivateStaffCommandHandler(
    IStaffManagementService service)
{
    public Task HandleAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return service.DeactivateAsync(id, cancellationToken);
    }
}