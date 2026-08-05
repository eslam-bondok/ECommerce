
using ECommerce.Domain.DomainErrors;
using FluentValidation;

namespace ECommerce.Application.Features.Products.GetProductsByCategory
{
    public class GetProductsByCategoryQueryValidator : AbstractValidator<GetProductsByCategoryQuery>
    {
        public GetProductsByCategoryQueryValidator()
        {
            RuleFor(x => x.CategoryId)
                .Must(categoryId => categoryId > 0)
                .WithMessage(CategoryErrors.InvalidId.Message)
                .WithErrorCode(CategoryErrors.InvalidId.Code);
        }
    }
}