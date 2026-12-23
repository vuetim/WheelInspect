using WheelInspect.Application.DTOs.Staff;
using WheelInspect.Application.Interfaces;

namespace WheelInspect.Application.Features.Staff.Commands;

public sealed class UpdateStaffCommandHandler(
    IStaffManagementService service)
{
    public Task<StaffDto> HandleAsync(
        Guid id,
        UpdateStaffRequest request,
        CancellationToken cancellationToken)
    {
        return service.UpdateAsync(
            id, request, cancellationToken);
    }
}