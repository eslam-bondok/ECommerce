

using ECommerce.Domain.DomainErrors;
using FluentValidation;

namespace ECommerce.Application.Features.Products.GetProduct
{
    public class GetProductQueryValidator : AbstractValidator<GetProductQuery>
    {
        public GetProductQueryValidator()
        {
            RuleFor(x => x.ProductId)
                .Must(productId => productId > 0)
                .WithMessage(ProductErrors.InvalidId.Message)
                .WithErrorCode(ProductErrors.InvalidId.Code);
        }
    }
}