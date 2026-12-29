using WheelInspect.Application.DTOs.Inspections;
using WheelInspect.Application.Exceptions;
using WheelInspect.Application.Interfaces;
using WheelInspect.Domain.Entities;

namespace WheelInspect.Application.Features.Inspections.Commands;

public sealed class CreateInspectionCommandHandler(
    IInspectionRepository inspectionRepository,
    IWheelRepository wheelRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<InspectionDto> HandleAsync(
        CreateInspectionRequest request,
        CancellationToken cancellationToken)
    {
        var inspection = new Inspection(request.WheelId);

        _ = await wheelRepository.GetByIdAsync(
                inspection.WheelId, cancellationToken)
            ?? throw new NotFoundException("Wheel not found.");

        inspectionRepository.Add(inspection);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return inspection.ToDto();
    }
}