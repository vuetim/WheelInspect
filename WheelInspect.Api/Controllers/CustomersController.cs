using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WheelInspect.Application.Constants;
using WheelInspect.Application.DTOs.Customers;
using WheelInspect.Application.Features.Customers.Commands;
using WheelInspect.Application.Features.Customers.Queries;

namespace WheelInspect.Api.Controllers;

[ApiController]
[Route("api/customers")]
[Authorize(Policy = Permissions.ViewRecords)]
public sealed class CustomersController : ControllerBase
{
    private readonly CreateCustomerCommandHandler _createHandler;
    private readonly GetCustomerByIdQueryHandler _getHandler;

    public CustomersController(
        CreateCustomerCommandHandler createHandler,
        GetCustomerByIdQueryHandler getHandler)
    {
        _createHandler = createHandler;
        _getHandler = getHandler;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CustomerDto), 201)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [Authorize(Policy = Permissions.ManageRecords)]
    public async Task<ActionResult<CustomerDto>> Create(
        CreateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var customer = await _createHandler.HandleAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = customer.Id },
            customer);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(CustomerDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<ActionResult<CustomerDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await _getHandler.HandleAsync(
            id,
            cancellationToken));
    }
}