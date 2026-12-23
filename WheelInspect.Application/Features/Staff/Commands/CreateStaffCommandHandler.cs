using WheelInspect.Application.DTOs.Staff;
using WheelInspect.Application.Interfaces;

namespace WheelInspect.Application.Features.Staff.Commands;

public sealed class CreateStaffCommandHandler(
    IStaffManagementService service)
{
    public Task<StaffDto> HandleAsync(
        CreateStaffRequest request,
        CancellationToken cancellationToken)
    {
        return service.CreateAsync(request, cancellationToken);
    }
}