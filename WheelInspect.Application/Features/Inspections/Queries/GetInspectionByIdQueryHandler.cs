using WheelInspect.Application.DTOs.Inspections;
using WheelInspect.Application.Exceptions;
using WheelInspect.Application.Interfaces;

namespace WheelInspect.Application.Features.Inspections.Queries;

public sealed class GetInspectionByIdQueryHandler(
    IInspectionRepository inspectionRepository)
{
    public async Task<InspectionDto> HandleAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var inspection = await inspectionRepository.GetByIdAsync(
                id, cancellationToken)
            ?? throw new NotFoundException("Inspection not found.");

        return inspection.ToDto();
    }
}