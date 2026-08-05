
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Orders.AddNewOrder
{
    public record AddNewOrderCommand(int CustomerId) : IRequest<Result<AddNewOrderResponse>>
    {

    }
}