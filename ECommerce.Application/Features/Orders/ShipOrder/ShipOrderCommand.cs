
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Orders.ShipOrder
{
    public record ShipOrderCommand(int OrderId) : IRequest<Result>
    {

    }
}