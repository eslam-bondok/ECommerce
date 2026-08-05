
using ECommerce.Application.Features.Products.GetProduct;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Products.GetAllProducts
{
    public record GetAllProductsQuery : IRequest<Result<IEnumerable<GetProductResponse>>>
    {
    }
}