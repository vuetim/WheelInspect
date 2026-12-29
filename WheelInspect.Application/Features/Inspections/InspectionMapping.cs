using WheelInspect.Application.DTOs.Inspections;
using WheelInspect.Domain.Entities;

namespace WheelInspect.Application.Features.Inspections;

internal static class InspectionMapping
{
    public static InspectionDto ToDto(this Inspection inspection)
    {
        return new InspectionDto(
            inspection.Id,
            inspection.WheelId,
            inspection.Status,
            inspection.Notes,
            inspection.CreatedAt,
            inspection.UpdatedAt,
            inspection.AnalyzedAt,
            inspection.ReviewedAt,
            inspection.ReviewedByUserId,
            inspection.Outcome);
    }
}