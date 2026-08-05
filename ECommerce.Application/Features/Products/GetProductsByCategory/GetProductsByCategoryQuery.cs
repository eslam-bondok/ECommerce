
using ECommerce.Application.Features.Products.GetProduct;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Products.GetProductsByCategory
{
    public record GetProductsByCategoryQuery(int CategoryId) : IRequest<Result<IEnumerable<GetProductResponse>>>
    {
    }
}