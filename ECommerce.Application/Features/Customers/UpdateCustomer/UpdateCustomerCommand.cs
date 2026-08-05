
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Customers.UpdateCustomer
{
    public record UpdateCustomerCommand(int CustomerId, string FirstName, string LastName, string Phone, string Street,
        string City, string PostalCode, string DateOfBirth, string Email, string Password) : IRequest<Result>
    {
    }
}