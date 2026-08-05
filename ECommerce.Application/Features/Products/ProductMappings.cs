
using ECommerce.Application.Features.Products.AddNewProduct;
using ECommerce.Application.Features.Products.GetProduct;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Features.Products
{
    public static class ProductMappings
    {
        public static AddNewProductResponse ToAddNewProductResponse(this Product product)
        {
            return new AddNewProductResponse(product.ProductId, product.Name, product.Price,
                product.Quantity, product.Description, product.CategoryId);
        }

        public static GetProductResponse ToGetProductResponse(this Product product)
        {
            return new GetProductResponse(product.ProductId, product.Name, product.Price, product.Quantity,
                product.Description, product.CategoryId, product.Category.Name);
        }

        public static IEnumerable<GetProductResponse> ToGetProductsResponse(this IEnumerable<Product> products)
        {
            var getAllProductsResponse = products.Select(product => new GetProductResponse(product.ProductId,
                product.Name, product.Price, product.Quantity, product.Description, product.CategoryId,
                product.Category.Name));

            return getAllProductsResponse;
        }
    }
}