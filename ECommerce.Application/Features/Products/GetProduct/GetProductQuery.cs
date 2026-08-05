
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Products.GetProduct
{
    public record GetProductQuery(int ProductId) : IRequest<Result<GetProductResponse>>
    {
    }
}