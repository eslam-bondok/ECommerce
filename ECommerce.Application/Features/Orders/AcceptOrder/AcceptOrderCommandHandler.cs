
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.IUnitOfWork;
using ECommerce.Domain.Shared;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace ECommerce.Application.Features.Orders.AcceptOrder
{
    public class AcceptOrderCommandHandler : IRequestHandler<AcceptOrderCommand, Result>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AcceptOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
        {
            this._orderRepository = orderRepository;
            this._unitOfWork = unitOfWork;
        }

        private async Task SaveToDatabase(Order order)
        {
            _orderRepository.UpdateOrder(order);

            await _unitOfWork.CommitChangesAsync();
        }

        public async Task<Result> Handle(AcceptOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetOrderByIdAsync(request.OrderId);

            if (order == null)
                return Result.Failure(OrderErrors.NotFound);

            var acceptOrderResult = order.Accept();

            if (acceptOrderResult.IsFailure)
                return acceptOrderResult;

            await SaveToDatabase(order);

            return Result.Success();
        }
    }
}