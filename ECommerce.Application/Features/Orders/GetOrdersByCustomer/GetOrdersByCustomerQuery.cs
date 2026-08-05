
using ECommerce.Application.Features.Orders.GetAllOrders;
using ECommerce.Application.Features.Orders.GetOrder;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Orders.GetOrdersByCustomer
{
    public record GetOrdersByCustomerQuery(int CustomerId) : IRequest<Result<IEnumerable<GetOrderResponse>>>
    {

    }
}