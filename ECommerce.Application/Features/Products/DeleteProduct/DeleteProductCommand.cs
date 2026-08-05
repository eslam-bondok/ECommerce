
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Products.DeleteProduct
{
    public record DeleteProductCommand(int ProductId) : IRequest<Result>
    {
    }
}