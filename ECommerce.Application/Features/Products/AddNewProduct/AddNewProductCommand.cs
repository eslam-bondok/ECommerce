
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Products.AddNewProduct
{
    public record AddNewProductCommand(string Name, decimal Price, int Quantity, string Description,
        int CategoryId) : IRequest<Result<AddNewProductResponse>>
    {

    }
}