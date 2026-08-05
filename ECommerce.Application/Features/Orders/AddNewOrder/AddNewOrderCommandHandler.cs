
using ECommerce.Application.ShoppingCart;
using ECommerce.Application.ShoppingCart.Cart_Item;
using ECommerce.Application.ShoppingCart.IShoppingCartService;
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.IUnitOfWork;
using ECommerce.Domain.Shared;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace ECommerce.Application.Features.Orders.AddNewOrder
{
    public class AddNewOrderCommandHandler : IRequestHandler<AddNewOrderCommand, Result<AddNewOrderResponse>>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly IUnitOfWork _unitOfWork;

        public AddNewOrderCommandHandler(IOrderRepository orderRepository, ICustomerRepository customerRepository,
            IShoppingCartService shoppingCartService, IUnitOfWork unitOfWork)
        {
            this._orderRepository = orderRepository;
            this._customerRepository = customerRepository;
            this._shoppingCartService = shoppingCartService;
            this._unitOfWork = unitOfWork;
        }

        private Result CheckProductAvailablilty(Product product, int orderedQuantity)
        {
            if (product.IsOutOfStock())
                return Result.Failure(new ProductError(product.Name).OutOfStockError());

            if (!product.IsQuantityAvailable(orderedQuantity))
                return Result.Failure(new ProductError(product.Name).QuantityUnavailable(orderedQuantity));

            return Result.Success();
        }

        private Result AddItemsToOrder(Order order, IEnumerable<CartItem> cartItems)
        { 
            foreach(var cartItem in cartItems)
            {
                var productAvailabilityResult = this.CheckProductAvailablilty(cartItem.Product, cartItem.Quantity);

                if (productAvailabilityResult.IsFailure)
                    return productAvailabilityResult;

                var addItemResult = order.AddOrderItem(cartItem.Product.ProductId, cartItem.UnitPrice, cartItem.Quantity);

                if (addItemResult.IsFailure)
                    return addItemResult;
            }

            return Result.Success();
        }

        private void DecreaseProductsQuantity(IEnumerable<CartItem> cartItems)
        {
            foreach (var cartItem in cartItems)
                cartItem.Product.DecreaseQuantity(cartItem.Quantity);
        }

        private async Task<Result> ProcessOrder(Order order)
        {
            var cartItems = await _shoppingCartService.GetCartItemsAsync(order.CustomerId);

            var addItemsToOrderResult = AddItemsToOrder(order, cartItems);

            if (addItemsToOrderResult.IsFailure)
                return Result<AddNewOrderResponse>.Failure(addItemsToOrderResult.Error);

            DecreaseProductsQuantity(cartItems);

            return Result.Success();
        }

        private async Task<Result> CheckCustomer(int customerId)
        {
            if (!await _customerRepository.DoesCustomerExistAsync(customerId))
                return Result.Failure(CustomerErrors.CustomerNotFound);

            if (!await _shoppingCartService.DoesCustomerHaveCartItemsAsync(customerId))
                return Result.Failure(OrderErrors.EmptyCart);

            return Result.Success();
        }

        private async Task SaveToDatabase(Order order)
        {
            _orderRepository.AddNewOrder(order);

            await _unitOfWork.CommitChangesAsync();

            _shoppingCartService.ClearCustomerCartAsync(order.CustomerId);
        }

        public async Task<Result<AddNewOrderResponse>> Handle(AddNewOrderCommand request, CancellationToken cancellationToken)
        {
            var checkCustomerResult = await CheckCustomer(request.CustomerId);

            if (checkCustomerResult.IsFailure)
                return Result<AddNewOrderResponse>.Failure(checkCustomerResult.Error);

            var createOrderResult = Order.Create(request.CustomerId);

            if (createOrderResult.IsFailure)
                return Result<AddNewOrderResponse>.Failure(createOrderResult.Error);

            Order newOrder = createOrderResult.Value;

            var processOrderResult = await ProcessOrder(newOrder);

            if (processOrderResult.IsFailure)
                return Result<AddNewOrderResponse>.Failure(processOrderResult.Error);

            await SaveToDatabase(newOrder);

            var addNewOrderResponse = newOrder.ToAddNewOrderResponse();

            return Result<AddNewOrderResponse>.Success(addNewOrderResponse);
        }
    }
}