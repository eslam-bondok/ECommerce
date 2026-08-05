
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Customers.DeleteCustomer
{
    public record DeleteCustomerCommand(int CustomerId) : IRequest<Result>
    {
    }
}