
using ECommerce.Application.Features.Orders.CancelOrder;
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.IUnitOfWork;
using ECommerce.Domain.Shared;
using MediatR;
using System.ComponentModel;
using System.Threading.Tasks;

namespace ECommerce.Application.Features.Orders.ShipOrder
{
    public class ShipOrderCommandHandler : IRequestHandler<ShipOrderCommand, Result>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ShipOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
        {
            this._orderRepository = orderRepository;
            this._unitOfWork = unitOfWork;
        }

        private async Task SaveToDatabase(Order order)
        {
            _orderRepository.UpdateOrder(order);

            await _unitOfWork.CommitChangesAsync();
        }

        public async Task<Result> Handle(ShipOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetOrderByIdAsync(request.OrderId);

            if (order == null)
                return Result.Failure(OrderErrors.NotFound);

            var shipOrderResult = order.Ship();

            if (shipOrderResult.IsFailure)
                return shipOrderResult;

            await SaveToDatabase(order);

            return Result.Success();
        }
    }
}