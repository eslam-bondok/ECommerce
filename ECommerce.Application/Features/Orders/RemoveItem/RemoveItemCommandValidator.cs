
using ECommerce.Domain.DomainErrors;
using FluentValidation;

namespace ECommerce.Application.Features.Orders.RemoveItem
{
    public class RemoveItemCommandValidator : AbstractValidator<RemoveItemCommand>
    {
        public RemoveItemCommandValidator()
        {
            RuleFor(x => x.OrderId)
                .Must(orderId => orderId > 0)
                .WithMessage(OrderErrors.InvalidId.Message)
                .WithErrorCode(OrderErrors.InvalidId.Code);

            RuleFor(x => x.ProductId)
                .Must(productId => productId > 0)
                .WithMessage(ProductErrors.InvalidId.Message)
                .WithErrorCode(ProductErrors.InvalidId.Code);
        }
    }
}