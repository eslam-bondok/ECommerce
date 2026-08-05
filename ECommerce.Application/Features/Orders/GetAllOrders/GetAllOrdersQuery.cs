
using ECommerce.Application.Features.Orders.GetOrder;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Orders.GetAllOrders
{
    public record GetAllOrdersQuery : IRequest<Result<IEnumerable<GetOrderResponse>>>
    {

    }
}