using System.ComponentModel.DataAnnotations;
using WheelInspect.Domain.Enums;

namespace WheelInspect.Application.DTOs.Inspections;

public sealed record ConfirmInspectionRequest(
    InspectionOutcome Outcome,
    [MaxLength(2000)] string? Notes);