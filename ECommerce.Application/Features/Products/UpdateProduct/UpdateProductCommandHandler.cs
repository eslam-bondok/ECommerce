
using AutoMapper;
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.IUnitOfWork;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Products.UpdateProduct
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Result>
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateProductCommandHandler(IProductRepository productRepository, ICategoryRepository categoryRepository,
            IUnitOfWork unitOfWork, IMapper mapper)
        {
            this._productRepository = productRepository;
            this._categoryRepository = categoryRepository;
            this._unitOfWork = unitOfWork;
            this._mapper = mapper;
        }

        private async Task<Result<Product>> GetProduct(int productId)
        {
            var product = await _productRepository.GetProductByIdAsync(productId);

            if (product == null)
                return Result<Product>.Failure(ProductErrors.NotFound);

            return Result<Product>.Success(product);
        }

        public async Task<Result> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var getProductResult = await GetProduct(request.productId);

            if (getProductResult.IsFailure)
                return Result.Failure(getProductResult.Error);

            var product = getProductResult.Value;

            if (!await _categoryRepository.DoesCategoryExistAsync(request.CategoryId))
                return Result.Failure(CategoryErrors.NotFound);

            var productDetails = _mapper.Map<ProductDetails>(request);

            product.Update(productDetails);

            _productRepository.UpdateProduct(product);

            await _unitOfWork.CommitChangesAsync();

            return Result.Success();
        }
    }
}