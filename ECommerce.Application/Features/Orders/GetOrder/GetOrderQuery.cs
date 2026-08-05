
using ECommerce.Application.Features.Orders.GetAllOrders;
using ECommerce.Application.Features.Orders.GetOrder;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Orders.GetOrder
{
    public record GetOrderQuery(int OrderId) : IRequest<Result<GetOrderResponse>>
    {

    }
}