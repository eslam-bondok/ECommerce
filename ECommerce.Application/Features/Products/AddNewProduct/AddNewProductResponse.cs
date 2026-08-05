
namespace ECommerce.Application.Features.Products.AddNewProduct
{
    public record AddNewProductResponse(int ProductId, string Name, decimal Price, int Quantity, string Description,
        int CategoryId)
    {
    }
}