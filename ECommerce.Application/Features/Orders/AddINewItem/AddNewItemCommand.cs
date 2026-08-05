
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Orders.AddINewItem
{
    public record AddNewItemCommand(int OrderId, int ProductId, int Quantity) : IRequest<Result>
    {

    } 
}