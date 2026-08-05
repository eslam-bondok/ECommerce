
using ECommerce.Domain.DomainErrors;
using FluentValidation;

namespace ECommerce.Application.Features.Products.DeleteProduct
{
    public class DeleteProductCommandValidator : AbstractValidator<DeleteProductCommand>
    {
        public DeleteProductCommandValidator()
        {
            RuleFor(x => x.ProductId)
                .Must(productId => productId > 0)
                .WithMessage(ProductErrors.InvalidId.Message)
                .WithErrorCode(ProductErrors.InvalidId.Code);
        }
    }
}