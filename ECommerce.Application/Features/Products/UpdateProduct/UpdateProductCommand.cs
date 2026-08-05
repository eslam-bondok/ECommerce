
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Products.UpdateProduct
{
    public record UpdateProductCommand(int productId, string Name, decimal Price, int Quantity, string Description,
        int CategoryId) : IRequest<Result>
    {
    }
}