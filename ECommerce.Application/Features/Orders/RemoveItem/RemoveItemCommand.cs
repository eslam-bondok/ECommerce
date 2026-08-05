
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Orders.RemoveItem
{
    public record RemoveItemCommand(int OrderId, int ProductId) : IRequest<Result>
    {

    }
}