
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.IUnitOfWork;
using ECommerce.Domain.Shared;
using MediatR;
using System.Threading.Tasks;

namespace ECommerce.Application.Features.Orders.AddINewItem
{
    public class AddNewItemCommandHandler : IRequestHandler<AddNewItemCommand, Result>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AddNewItemCommandHandler(IOrderRepository orderRepository, IProductRepository productRepository,
            IUnitOfWork unitOfWork)
        {
            this._orderRepository = orderRepository;
            this._productRepository = productRepository;
            this._unitOfWork = unitOfWork;
        }

        private async Task<Result<Product>> GetAvailableProduct(int productId, int orderedQuantity)
        {
            var product = await _productRepository.GetProductByIdAsync(productId);

            if (product == null)
                return Result<Product>.Failure(ProductErrors.NotFound);

            if (product.IsOutOfStock())
                return Result<Product>.Failure(new ProductError(product.Name).OutOfStockError());

            if (!product.IsQuantityAvailable(orderedQuantity))
                return Result<Product>.Failure(new ProductError(product.Name).QuantityUnavailable(orderedQuantity));

            return Result<Product>.Success(product);
        }

        private async Task SaveToDatabase(Order order, Product product)
        {
            _orderRepository.UpdateOrder(order);

            _productRepository.UpdateProduct(product);

            await _unitOfWork.CommitChangesAsync();
        }

        public async Task<Result> Handle(AddNewItemCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetOrderByIdAsync(request.OrderId);

            if (order == null)
                return Result.Failure(OrderErrors.NotFound);

            var getProductResult = await GetAvailableProduct(request.ProductId, request.Quantity);

            if (getProductResult.IsFailure)
                return getProductResult;

            var product = getProductResult.Value;

            var addItemResult = order.AddOrderItem(request.ProductId, product.Price, request.Quantity);
            
            if (addItemResult.IsFailure)
                return addItemResult;

            product.DecreaseQuantity(request.Quantity);

            await SaveToDatabase(order, product);

            return Result.Success();
        }
    }
}