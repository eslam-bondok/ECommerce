
using ECommerce.Application.Features.Products.GetProduct;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Products.GetAllProducts
{
    public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, Result<IEnumerable<GetProductResponse>>>
    {
        private readonly IProductRepository _productRepository;

        public GetAllProductsQueryHandler(IProductRepository productRepository)
        {
            this._productRepository = productRepository;
        }

        public async Task<Result<IEnumerable<GetProductResponse>>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            var products = await _productRepository.GetAllProductsAsync();

            var getAllProductsResponse = products.ToGetProductsResponse();

            return Result<IEnumerable<GetProductResponse>>.Success(getAllProductsResponse);
        }
    }
}