
using ECommerce.Domain.DomainErrors;
using FluentValidation;

namespace ECommerce.Application.Features.Categories.GetCategory
{
    public class GetCategoryQueryValidator : AbstractValidator<GetCategoryQuery>
    {
        public GetCategoryQueryValidator()
        {
            RuleFor(x => x.CategoryId)
                .Must(x => x > 0)
                .WithMessage(CategoryErrors.InvalidId.Message)
                .WithErrorCode(CategoryErrors.InvalidId.Code);
        }
    }
}