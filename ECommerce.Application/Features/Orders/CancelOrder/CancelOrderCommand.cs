
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Orders.CancelOrder
{
    public record CancelOrderCommand(int OrderId) : IRequest<Result>
    {

    }
}