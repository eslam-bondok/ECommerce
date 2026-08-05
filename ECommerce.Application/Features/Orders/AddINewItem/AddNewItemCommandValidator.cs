
using ECommerce.Domain.DomainErrors;
using FluentValidation;

namespace ECommerce.Application.Features.Orders.AddINewItem
{
    public class AddNewItemCommandValidator : AbstractValidator<AddNewItemCommand>
    {
        public AddNewItemCommandValidator()
        {
            RuleFor(x => x.OrderId)
                .Must(orderId => orderId > 0)
                .WithMessage(OrderErrors.InvalidId.Message)
                .WithErrorCode(OrderErrors.InvalidId.Code);

            RuleFor(x => x.ProductId)
                .Must(productId => productId > 0)
                .WithMessage(ProductErrors.InvalidId.Message)
                .WithErrorCode(ProductErrors.InvalidId.Code);

            RuleFor(x => x.Quantity)
                .Must(quantity => quantity > 0)
                .WithMessage(ProductErrors.InvalidQuantity.Message)
                .WithErrorCode(ProductErrors.InvalidQuantity.Code);
        }
    }
}