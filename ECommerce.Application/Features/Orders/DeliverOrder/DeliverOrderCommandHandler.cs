
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.IUnitOfWork;
using ECommerce.Domain.Shared;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace ECommerce.Application.Features.Orders.DeliverOrder
{
    public class DeliverOrderCommandHandler : IRequestHandler<DeliverOrderCommand, Result>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeliverOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
        {
            this._orderRepository = orderRepository;
            this._unitOfWork = unitOfWork;
        }

        private async Task SaveToDatabase(Order order)
        {
            _orderRepository.UpdateOrder(order);

            await _unitOfWork.CommitChangesAsync();
        }

        public async Task<Result> Handle(DeliverOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetOrderByIdAsync(request.OrderId);

            if (order == null)
                return Result.Failure(OrderErrors.NotFound);

            var deliverOrderResult = order.Deliver();

            if (deliverOrderResult.IsFailure)
                return deliverOrderResult;

            await SaveToDatabase(order);

            return Result.Success();
        }
    }
}