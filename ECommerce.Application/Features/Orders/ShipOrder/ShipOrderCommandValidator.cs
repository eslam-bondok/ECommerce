
using ECommerce.Domain.DomainErrors;
using FluentValidation;

namespace ECommerce.Application.Features.Orders.ShipOrder
{
    public class ShipOrderCommandValidator : AbstractValidator<ShipOrderCommand>
    {
        public ShipOrderCommandValidator()
        {
            RuleFor(x => x.OrderId)
                .Must(orderId => orderId > 0)
                .WithMessage(OrderErrors.InvalidId.Message)
                .WithErrorCode(OrderErrors.InvalidId.Code);
        }
    }
}