using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.IUnitOfWork;
using ECommerce.Domain.Shared;
using MediatR;
using System;
using System.Threading.Tasks;

namespace ECommerce.Application.Features.Orders.RemoveItem
{
    public class RemoveItemCommandHandler : IRequestHandler<RemoveItemCommand, Result>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RemoveItemCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
        {
            this._orderRepository = orderRepository;
            this._unitOfWork = unitOfWork;
        }

        private async Task SaveToDatabase(Order order)
        {
            if (order.HasItems())
                _orderRepository.UpdateOrder(order);
            else
                _orderRepository.DeleteOrder(order);

            await _unitOfWork.CommitChangesAsync();
        }

        public async Task<Result> Handle(RemoveItemCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetOrderByIdAsync(request.OrderId);

            if (order == null)
                return Result.Failure(OrderErrors.NotFound);

            var removeItemResult = order.RemoveOrderItem(request.ProductId);

            if (removeItemResult.IsFailure)
                return removeItemResult;

            await SaveToDatabase(order);

            return Result.Success();
        }
    }
}