
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Customers.AddNewCustomer
{
    public record AddNewCustomerCommand(string FirstName, string LastName, string Phone, string Street, string City,
        string PostalCode, string DateOfBirth, string Email, string Password) : IRequest<Result<AddNewCustomerResponse>>
    {

    }
}