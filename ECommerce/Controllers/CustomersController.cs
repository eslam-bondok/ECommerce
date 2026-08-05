using ECommerce.Application.Features.Customers.AddNewCustomer;
using ECommerce.Application.Features.Customers.DeleteCustomer;
using ECommerce.Application.Features.Customers.GetAllCustomers;
using ECommerce.Application.Features.Customers.GetCustomer;
using ECommerce.Application.Features.Customers.UpdateCustomer;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{
    [Route("[Controller]")]
    public class CustomersController : BaseController
    {
        private readonly ISender _sender;

        public CustomersController(ISender sender)
        {
            this._sender = sender;
        }

        [HttpPost("Register", Name = "AddNewCustomer")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<AddNewCustomerResponse>> AddNewCustomer(AddNewCustomerCommand command)
        {
            var response = await _sender.Send(command);

            if (response.IsFailure)
            {
                return HandleFailure(response);
            }

            return CreatedAtRoute("GetCustomerById", new { customerId = response.Value.CustomerId }, response.Value);
        }

        [Authorize(Roles = "Customer")]
        [HttpPut("UpdateCustomer", Name = "UpdateCustomer")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> UpdateCustomer(UpdateCustomerCommand command)
        {
            var response = await _sender.Send(command);

            if (response.IsFailure)
            {
                return HandleFailure(response);
            }

            return NoContent();
        }

        [Authorize(Roles = "Admin,Customer")]
        [HttpDelete("Delete/{customerId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteCustomer(int customerId)
        {
            var response = await _sender.Send(new DeleteCustomerCommand(customerId));

            if (response.IsFailure)
            {
                return HandleFailure(response);
            }

            return NoContent();
        }

        [Authorize(Roles = "Admin,Customer")]
        [HttpGet("{customerId}", Name = "GetCustomerById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<GetCustomerResponse>> GetCustomerById(int customerId)
        {
            var response = await _sender.Send(new GetCustomerQuery(customerId));

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("All", Name = "GetAllCustomers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<GetCustomerResponse>>> GetAllCustomers()
        {
            var response = await _sender.Send(new GetAllCustomersQuery());

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }
    }
}