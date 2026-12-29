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
    public Guid? ReviewedByUserId { get; private set; }
    public InspectionOutcome? Outcome { get; private set; }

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

    public void Confirm(Guid reviewerId, InspectionOutcome outcome, string? notes)
    {
        EnsureReviewable();

        if (reviewerId == Guid.Empty)
            throw new DomainException("Reviewer is required.");

        if (!Enum.IsDefined(outcome))
            throw new DomainException("Choose a valid inspection outcome.");

        var trimmedNotes = notes?.Trim();

        if (trimmedNotes is { Length: > 2000 })
            throw new DomainException("Notes cannot exceed 2000 characters.");

        Status = InspectionStatus.Confirmed;
        Outcome = outcome;
        ReviewedByUserId = reviewerId;
        ReviewedAt = DateTimeOffset.UtcNow;
        Notes = string.IsNullOrEmpty(trimmedNotes) ? null : trimmedNotes;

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
        if (Status is not (InspectionStatus.Pending or InspectionStatus.Analyzed))
        {
            throw new DomainException("Inspection has already been reviewed.");
        }
    }
}