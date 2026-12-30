using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Services;
using TruckTrack.API.Extensions;

namespace TruckTrack.API.Controllers
{
    // Customer management (FR-08, FR-09). Only dispatchers and admins can manage customers.
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Dispatcher")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public class CustomersController(ICustomerService customerService) : ControllerBase
    {
        // FR-09: Get customers with pagination, search, filter and sorting.
        [HttpGet]
        [ProducesResponseType(typeof(PagedResultDto<CustomerDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResultDto<CustomerDto>>> GetCustomers(
            [FromQuery] CustomerQueryParamsDto queryParams,
            CancellationToken ct)
        {
            var customers = await customerService.GetCustomersAsync(queryParams, ct);
            return Ok(customers);
        }

        // FR-08: Get one customer with its delivery zones.
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(CustomerDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CustomerDetailsDto>> GetCustomerById(
            int id,
            CancellationToken ct)
        {
            var customer = await customerService.GetCustomerByIdAsync(id, ct);
            return Ok(customer);
        }

        // FR-08: Create a new customer.
        [HttpPost]
        [ProducesResponseType(typeof(CustomerDetailsDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CustomerDetailsDto>> CreateCustomer(
            [FromBody] CreateCustomerDto dto,
            CancellationToken ct)
        {
            var customer = await customerService.CreateCustomerAsync(dto, User.GetRequiredUserId(), ct);
            return CreatedAtAction(nameof(GetCustomerById), new { id = customer.Id }, customer);
        }

        // FR-08: Update a customer's name, phone and email.
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(CustomerDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CustomerDetailsDto>> UpdateCustomer(
            int id,
            [FromBody] UpdateCustomerDto dto,
            CancellationToken ct)
        {
            var customer = await customerService.UpdateCustomerAsync(id, dto, User.GetRequiredUserId(), ct);
            return Ok(customer);
        }

        // FR-08: Delete a customer. Returns 409 if the customer has trips; deactivate it instead.
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> DeleteCustomer(int id, CancellationToken ct)
        {
            await customerService.DeleteCustomerAsync(id, User.GetRequiredUserId(), ct);
            return NoContent();
        }

        // FR-08: Deactivate a customer. An inactive customer cannot be chosen for a new trip.
        [HttpPost("{id:int}/deactivate")]
        [ProducesResponseType(typeof(CustomerDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CustomerDetailsDto>> DeactivateCustomer(
            int id,
            CancellationToken ct)
        {
            var customer = await customerService.DeactivateCustomerAsync(id, User.GetRequiredUserId(), ct);
            return Ok(customer);
        }
    }
}