using WheelInspect.Application.DTOs.Staff;
using WheelInspect.Application.Interfaces;

namespace WheelInspect.Application.Features.Staff.Queries;

public sealed class GetStaffByIdQueryHandler(
    IStaffManagementService service)
{
    public Task<StaffDto> HandleAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return service.GetByIdAsync(id, cancellationToken);
    }
}