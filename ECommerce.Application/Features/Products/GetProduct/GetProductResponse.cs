
namespace ECommerce.Application.Features.Products.GetProduct
{
    public record GetProductResponse(int ProductId, string Name, decimal Price, int Quantity, string Description,
        int CategoryId, string CategoryName)
    {
    }
} 