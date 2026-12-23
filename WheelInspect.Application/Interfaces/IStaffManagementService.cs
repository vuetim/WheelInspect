using WheelInspect.Application.DTOs.Staff;

namespace WheelInspect.Application.Interfaces;

public interface IStaffManagementService
{
    Task<StaffDto> CreateAsync(
        CreateStaffRequest request,
        CancellationToken cancellationToken);

    Task<StaffDto> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    Task<StaffPageDto> GetAllAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken);
    Task<StaffDto> UpdateAsync(
    Guid id,
    UpdateStaffRequest request,
    CancellationToken cancellationToken);

    Task ActivateAsync(
        Guid id,
        CancellationToken cancellationToken);

    Task ResetPasswordAsync(
        Guid id,
        ResetStaffPasswordRequest request,
        CancellationToken cancellationToken);
    Task DeactivateAsync(
        Guid id,
        CancellationToken cancellationToken);
}