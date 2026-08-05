
using ECommerce.Application.Features.Orders.GetAllOrders;
using ECommerce.Application.Features.Orders.GetOrder;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.Shared;
using MediatR;
using System.Threading.Tasks;

namespace ECommerce.Application.Features.Orders.GetOrdersByStatus
{
    public class GetOrdersByStatusQueryHandler : IRequestHandler<GetOrdersByStatusQuery, Result<IEnumerable<GetOrderResponse>>>
    {
        private IOrderRepository _orderRepository;

        public GetOrdersByStatusQueryHandler(IOrderRepository orderRepository)
        {
            this._orderRepository = orderRepository;
        }

        public async Task<Result<IEnumerable<GetOrderResponse>>> Handle(GetOrdersByStatusQuery request, CancellationToken cancellationToken)
        {
            var orders = await _orderRepository.GetAllOrdersByStatusAsync(request.OrderStatus);

            var getOrdersResponse = orders.ToGetOrdersResponse();

            return Result<IEnumerable<GetOrderResponse>>.Success(getOrdersResponse);
        }
    }
}