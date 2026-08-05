
using ECommerce.Domain.DomainErrors;
using FluentValidation;

namespace ECommerce.Application.Features.Orders.AcceptOrder
{
    public class AcceptOrderCommandValidator : AbstractValidator<AcceptOrderCommand>
    {
        public AcceptOrderCommandValidator()
        {
            RuleFor(x => x.OrderId)
                .Must(orderId => orderId > 0)
                .WithMessage(OrderErrors.InvalidId.Message)
                .WithErrorCode(OrderErrors.InvalidId.Code);
        }
    }
}