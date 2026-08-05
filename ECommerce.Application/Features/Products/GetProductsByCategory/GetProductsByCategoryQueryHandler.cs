
using ECommerce.Application.Features.Products.GetProduct;
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Products.GetProductsByCategory
{
    public class GetProductsByCategoryQueryHandler : IRequestHandler<GetProductsByCategoryQuery, Result<IEnumerable<GetProductResponse>>>
    {
        private IProductRepository _productRepository;
        private ICategoryRepository _categoryRepository;

        public GetProductsByCategoryQueryHandler(IProductRepository productRepository
            , ICategoryRepository categoryRepository)
        {
            this._productRepository = productRepository;
            this._categoryRepository = categoryRepository;
        }

        public async Task<Result<IEnumerable<GetProductResponse>>> Handle(GetProductsByCategoryQuery request, CancellationToken cancellationToken)
        {
            if (!await _categoryRepository.DoesCategoryExistAsync(request.CategoryId))
                return Result<IEnumerable<GetProductResponse>>.Failure(CategoryErrors.NotFound);

            var products = await _productRepository.GetProductsByCategoryIdAsync(request.CategoryId);

            var getProductsByCategoryResponse = products.ToGetProductsResponse();

            return Result<IEnumerable<GetProductResponse>>.Success(getProductsByCategoryResponse);
        }
    }
}