
using ECommerce.Domain.DomainErrors;
using FluentValidation;

namespace ECommerce.Application.Features.Orders.DeliverOrder
{
    public class DeliverOrderCommandValidator : AbstractValidator<DeliverOrderCommand>
    {
        public DeliverOrderCommandValidator()
        {
            RuleFor(x => x.OrderId)
                .Must(orderId => orderId > 0)
                .WithMessage(OrderErrors.InvalidId.Message)
                .WithErrorCode(OrderErrors.InvalidId.Code);
        }
    }
}