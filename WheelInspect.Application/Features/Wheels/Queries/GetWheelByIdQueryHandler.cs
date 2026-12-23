using WheelInspect.Application.DTOs.Wheels;
using WheelInspect.Application.Exceptions;
using WheelInspect.Application.Interfaces;

namespace WheelInspect.Application.Features.Wheels.Queries;

public sealed class GetWheelByIdQueryHandler
{
    private readonly IWheelRepository _repository;

    public GetWheelByIdQueryHandler(IWheelRepository repository)
    {
        _repository = repository;
    }

    public async Task<WheelDto> HandleAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var wheel = await _repository.GetByIdAsync(
            id,
            cancellationToken)
            ?? throw new NotFoundException("Wheel not found.");

        return wheel.ToDto();
    }
}