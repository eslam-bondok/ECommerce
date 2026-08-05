
using ECommerce.Application.Features.Orders.GetAllOrders;
using ECommerce.Application.Features.Orders.GetOrder;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Orders.GetOrdersByStatus
{
    public record GetOrdersByStatusQuery(OrderStatus OrderStatus) : IRequest<Result<IEnumerable<GetOrderResponse>>>
    {

    }
}