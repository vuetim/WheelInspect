using WheelInspect.Domain.Entities;

namespace WheelInspect.Application.Interfaces;

public interface IInspectionRepository
{
    Task<Inspection?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);
    Task<Inspection?> GetForUpdateAsync(
    Guid id,
    CancellationToken cancellationToken);
    void Add(Inspection inspection);
}