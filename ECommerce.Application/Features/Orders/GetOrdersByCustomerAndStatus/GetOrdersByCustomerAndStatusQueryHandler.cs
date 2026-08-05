
using ECommerce.Application.Features.Orders.GetAllOrders;
using ECommerce.Application.Features.Orders.GetOrder;
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.Shared;
using MediatR;
using System.Threading.Tasks;

namespace ECommerce.Application.Features.Orders.GetOrdersByCustomerAndStatus
{
    public class GetOrdersByCustomerAndStatusQueryHandler : IRequestHandler<GetOrdersByCustomerAndStatusQuery, Result<IEnumerable<GetOrderResponse>>>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICustomerRepository _customerRepository;

        public GetOrdersByCustomerAndStatusQueryHandler(IOrderRepository orderRepository,
            ICustomerRepository customerRepository)
        {
            this._orderRepository = orderRepository;
            this._customerRepository = customerRepository;
        }

        public async Task<Result<IEnumerable<GetOrderResponse>>> Handle(GetOrdersByCustomerAndStatusQuery request, CancellationToken cancellationToken)
        {
            var doesCustomerExist = await _customerRepository.DoesCustomerExistAsync(request.CustomerID);

            if (!doesCustomerExist)
                return Result<IEnumerable<GetOrderResponse>>.Failure(CustomerErrors.CustomerNotFound);

            var orders = await _orderRepository.GetOrdersByCustomerIdAndStatusAsync(request.CustomerID, request.orderStatus);

            var getOrdersResponse = orders.ToGetOrdersResponse();

            return Result<IEnumerable<GetOrderResponse>>.Success(getOrdersResponse);
        }
    }
}