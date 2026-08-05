
using ECommerce.Application.Features.Orders.GetOrder;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.Shared;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace ECommerce.Application.Features.Orders.GetAllOrders
{
    public class GetAllOrdersQueryHandler : IRequestHandler<GetAllOrdersQuery, Result<IEnumerable<GetOrderResponse>>>
    {
        private readonly IOrderRepository _orderRepository;
        public GetAllOrdersQueryHandler(IOrderRepository orderRepository)
        {
            this._orderRepository = orderRepository;
        }

        public async Task<Result<IEnumerable<GetOrderResponse>>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
        {
            var orders = await _orderRepository.GetAllOrdersAsync();

            var getOrdersResponse = orders.ToGetOrdersResponse();

            return Result<IEnumerable<GetOrderResponse>>.Success(getOrdersResponse);
        }
    }
}