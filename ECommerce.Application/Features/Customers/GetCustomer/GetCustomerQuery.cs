
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Customers.GetCustomer
{
    public record GetCustomerQuery(int CustomerId) : IRequest<Result<GetCustomerResponse>>
    {
    }
}