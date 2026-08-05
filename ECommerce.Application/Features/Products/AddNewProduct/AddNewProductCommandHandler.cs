
using AutoMapper;
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.IUnitOfWork;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Products.AddNewProduct
{
    public class AddNewProductCommandHandler : IRequestHandler<AddNewProductCommand, Result<AddNewProductResponse>>
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AddNewProductCommandHandler(IProductRepository productRepository, ICategoryRepository categoryRepository,
            IUnitOfWork unitOfWork, IMapper mapper)
        {
            this._productRepository = productRepository;
            this._categoryRepository = categoryRepository;
            this._unitOfWork = unitOfWork;
            this._mapper = mapper;
        }

        public async Task<Result<AddNewProductResponse>> Handle(AddNewProductCommand request, CancellationToken cancellationToken)
        {
            if (! await _categoryRepository.DoesCategoryExistAsync(request.CategoryId))
                return Result<AddNewProductResponse>.Failure(CategoryErrors.NotFound);

            ProductDetails productDetails = _mapper.Map<ProductDetails>(request);

            Result<Product> createProductResult = Product.Create(productDetails);

            if (createProductResult.IsFailure)
                return Result<AddNewProductResponse>.Failure(createProductResult.Error);

            var newProduct = createProductResult.Value;

            _productRepository.AddNewProduct(newProduct);

            await _unitOfWork.CommitChangesAsync();

            var addNewProductResponse = newProduct.ToAddNewProductResponse();

            return Result<AddNewProductResponse>.Success(addNewProductResponse);
        }
    }
}