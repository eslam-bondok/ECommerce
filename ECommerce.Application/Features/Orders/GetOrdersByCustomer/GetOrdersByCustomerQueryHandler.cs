
using ECommerce.Application.Features.Orders.GetAllOrders;
using ECommerce.Application.Features.Orders.GetOrder;
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.Shared;
using MediatR;
using System.Threading.Tasks;

namespace ECommerce.Application.Features.Orders.GetOrdersByCustomer
{
    public class GetOrdersByCustomerQueryHandler : IRequestHandler<GetOrdersByCustomerQuery, Result<IEnumerable<GetOrderResponse>>>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICustomerRepository _customerRepository;

        public GetOrdersByCustomerQueryHandler(IOrderRepository orderRepository, ICustomerRepository customerRepository)
        {
            this._orderRepository = orderRepository;
            this._customerRepository = customerRepository;
        }

        public async Task<Result<IEnumerable<GetOrderResponse>>> Handle(GetOrdersByCustomerQuery request, CancellationToken cancellationToken)
        {
            if (!await _customerRepository.DoesCustomerExistAsync(request.CustomerId))
                return Result<IEnumerable<GetOrderResponse>>.Failure(CustomerErrors.CustomerNotFound);

            var orders = await _orderRepository.GetOrdersByCustomerIdAsync(request.CustomerId);

            var getOrdersResponse = orders.ToGetOrdersResponse();

            return Result<IEnumerable<GetOrderResponse>>.Success(getOrdersResponse);
        }
    }
}