using WheelInspect.Domain.Enums;
using WheelInspect.Domain.Exceptions;

namespace WheelInspect.Domain.Entities;

public sealed class Inspection : Entity
{
    public Guid WheelId { get; private set; }

    public InspectionStatus Status { get; private set; }

    public string? Notes { get; private set; }
    public DateTimeOffset? AnalyzedAt { get; private set; }
    public DateTimeOffset? ReviewedAt { get; private set; }

    private Inspection()
    {
    }

    public Inspection(Guid wheelId)
    {
        if (wheelId == Guid.Empty)
            throw new DomainException("Wheel is required.");

        WheelId = wheelId;
        Status = InspectionStatus.Pending;
    }

    public void MarkAsAnalyzed()
    {
        if (Status != InspectionStatus.Pending)
            throw new DomainException("Inspection cannot be analyzed.");

        Status = InspectionStatus.Analyzed;
        AnalyzedAt = DateTimeOffset.UtcNow;

        MarkAsUpdated();
    }

    public void Confirm(string? notes)
    {
        EnsureReviewable();

        Status = InspectionStatus.Confirmed;
        Notes = notes?.Trim();
        ReviewedAt = DateTimeOffset.UtcNow;

        MarkAsUpdated();
    }

    public void Reject(string reason)
    {
        EnsureReviewable();

        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("Rejection reason is required.");

        Status = InspectionStatus.Rejected;
        Notes = reason.Trim();
        ReviewedAt = DateTimeOffset.UtcNow;

        MarkAsUpdated();
    }

    private void EnsureReviewable()
    {
        if (Status is not (InspectionStatus.Pending
            or InspectionStatus.Analyzed))
        {
            throw new DomainException(
                "Inspection has already been reviewed.");
        }
    }
}