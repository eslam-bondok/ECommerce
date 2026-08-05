
using ECommerce.Domain.DomainErrors;
using FluentValidation;

namespace ECommerce.Application.Features.Products.UpdateProduct
{
    public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
    {
        public UpdateProductCommandValidator()
        {
            RuleFor(x => x.productId)
                .Must(productId => productId > 0)
                .WithMessage(ProductErrors.InvalidId.Message)
                .WithErrorCode(ProductErrors.InvalidId.Code);

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage(ProductErrors.EmptyName.Message)
                .WithErrorCode(ProductErrors.EmptyName.Code);

            RuleFor(x => x.Price)
                .Must(price => price > 0)
                .WithMessage(ProductErrors.InvalidPrice.Message)
                .WithErrorCode(ProductErrors.InvalidPrice.Code);

            RuleFor(x => x.Quantity)
                .Must(quantity => quantity >= 0)
                .WithMessage(ProductErrors.InvalidQuantity.Message)
                .WithErrorCode(ProductErrors.InvalidQuantity.Code);

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage(ProductErrors.EmptyDescription.Message)
                .WithErrorCode(ProductErrors.EmptyDescription.Code);

            RuleFor(x => x.CategoryId)
                .Must(categoryId => categoryId > 0)
                .WithMessage(CategoryErrors.InvalidId.Message)
                .WithErrorCode(CategoryErrors.InvalidId.Code);
        }
    }
}