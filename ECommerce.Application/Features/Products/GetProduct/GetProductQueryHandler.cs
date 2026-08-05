
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Products.GetProduct
{
    public class GetProductQueryHandler : IRequestHandler<GetProductQuery, Result<GetProductResponse>>
    {
        private readonly IProductRepository _productRepository;

        public GetProductQueryHandler(IProductRepository productRepository)
        {
            this._productRepository = productRepository;
        }

        public async Task<Result<GetProductResponse>> Handle(GetProductQuery request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetProductByIdAsync(request.ProductId);

            if (product == null)
                return Result<GetProductResponse>.Failure(ProductErrors.NotFound);

            var getProductResponse = product.ToGetProductResponse();

            return Result<GetProductResponse>.Success(getProductResponse);
        }
    }
}