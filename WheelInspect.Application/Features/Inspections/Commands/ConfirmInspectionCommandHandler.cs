using WheelInspect.Application.DTOs.Inspections;
using WheelInspect.Application.Exceptions;
using WheelInspect.Application.Interfaces;
using WheelInspect.Domain.Enums;

namespace WheelInspect.Application.Features.Inspections.Commands;

public sealed class ConfirmInspectionCommandHandler(
    IInspectionRepository inspectionRepository,
    ICurrentUser currentUser,
    IAuditLogWriter auditLogWriter,
    IUnitOfWork unitOfWork)
{
    public async Task<InspectionDto> HandleAsync(
        Guid id,
        ConfirmInspectionRequest request,
        CancellationToken cancellationToken)
    {
        var inspection = await inspectionRepository.GetForUpdateAsync(
                id, cancellationToken)
            ?? throw new NotFoundException("Inspection not found.");

        if (inspection.Status is InspectionStatus.Confirmed
            or InspectionStatus.Rejected)
        {
            throw new ConflictException("Inspection has already been reviewed.");
        }

        var reviewerId = currentUser.UserId;
        inspection.Confirm(reviewerId, request.Outcome, request.Notes);

        auditLogWriter.Add(
            reviewerId,
            "Inspection",
            inspection.Id,
            "Confirmed",
            $"Outcome: {request.Outcome}");

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return inspection.ToDto();
    }
}