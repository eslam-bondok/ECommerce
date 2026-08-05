
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Orders.AcceptOrder
{
    public record AcceptOrderCommand(int OrderId) : IRequest<Result>
    {

    }
}