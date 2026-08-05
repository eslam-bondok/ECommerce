
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Orders.DeliverOrder
{
    public record DeliverOrderCommand(int OrderId) : IRequest<Result>
    {

    }
}