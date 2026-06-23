using Logistics.API.Extensions;
using Logistics.Application.DTOs.Customers;
using Logistics.Application.Interfaces;
using FluentValidation;
using Logistics.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.API.Controllers;

/// <summary>
/// Customer management endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = $"{UserRole.Admin},{UserRole.Customer}")]
[Produces("application/json")]
public class CustomersController(
    ICustomerService customerService,
    IValidator<CreateCustomerRequest> createValidator) : ControllerBase
{
    /// <summary>
    /// Creates a new customer profile.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = UserRole.Admin)]
    [ProducesResponseType(typeof(Models.ApiResponse<CustomerResponse>), StatusCodes.Status200OK)]
    public Task<IResult> Create(
        [FromBody] CreateCustomerRequest request,
        CancellationToken cancellationToken) =>
        ResultExtensions.ValidateAndExecuteAsync(
            request,
            createValidator,
            () => customerService.CreateAsync(request, cancellationToken));

    /// <summary>
    /// Gets a customer by unique identifier.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Models.ApiResponse<CustomerResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Models.ApiResponse<CustomerResponse>), StatusCodes.Status404NotFound)]
    public async Task<IResult> GetById(Guid id, CancellationToken cancellationToken) =>
        (await customerService.GetByIdAsync(id, cancellationToken)).ToHttpResult();

    /// <summary>
    /// Gets all customers.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = UserRole.Admin)]
    [ProducesResponseType(typeof(Models.ApiResponse<IReadOnlyList<CustomerResponse>>), StatusCodes.Status200OK)]
    public async Task<IResult> GetAll(CancellationToken cancellationToken) =>
        (await customerService.GetAllAsync(cancellationToken)).ToHttpResult();
}
