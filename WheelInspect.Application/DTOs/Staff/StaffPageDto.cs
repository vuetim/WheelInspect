namespace WheelInspect.Application.DTOs.Staff;

public sealed record StaffPageDto(
    IReadOnlyList<StaffDto> Items,
    int Page,
    int PageSize,
    int TotalCount
);