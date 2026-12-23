using WheelInspect.Application.DTOs.Staff;
using WheelInspect.Application.Interfaces;

namespace WheelInspect.Application.Features.Staff.Queries;

public sealed class GetStaffQueryHandler(
    IStaffManagementService service)
{
    public Task<StaffPageDto> HandleAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        return service.GetAllAsync(
            page, pageSize, cancellationToken);
    }
}