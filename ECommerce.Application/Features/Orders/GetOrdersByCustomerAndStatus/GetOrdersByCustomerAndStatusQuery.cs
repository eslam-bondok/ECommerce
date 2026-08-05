
using ECommerce.Application.Features.Orders.GetAllOrders;
using ECommerce.Application.Features.Orders.GetOrder;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Orders.GetOrdersByCustomerAndStatus
{
    public record GetOrdersByCustomerAndStatusQuery(int CustomerID, OrderStatus orderStatus) : IRequest<Result<IEnumerable<GetOrderResponse>>>
    {

    }
}