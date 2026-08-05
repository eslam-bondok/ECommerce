
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.ISoftDeletableInterface;
using ECommerce.Domain.IUnitOfWork;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Products.DeleteProduct
{
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Result>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteProductCommandHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            this._productRepository = productRepository;
            this._unitOfWork = unitOfWork;
        }

        private void RemoveProductInfo(Product product)
        {
            ((ISoftDeletable)product).Delete();
        }

        public async Task<Result> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetProductByIdAsync(request.ProductId);

            if (product == null)
                return Result.Failure(ProductErrors.NotFound);

            RemoveProductInfo(product);

            await _unitOfWork.CommitChangesAsync();

            return Result.Success();
        }
    }
}