
using ECommerce.Application.Features.Customers.GetCustomer;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Customers.GetAllCustomers
{
    public record GetAllCustomersQuery : IRequest<Result<IEnumerable<GetCustomerResponse>>>
    {
    }
}