
using ECommerce.Domain.DomainErrors;
using FluentValidation;

namespace ECommerce.Application.Features.Categories.UpdateCategory
{
    public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
    {
        public UpdateCategoryCommandValidator()
        {
            RuleFor(x => x.CategoryId)
                .Must(x => x > 0)
                .WithMessage(CategoryErrors.InvalidId.Message)
                .WithErrorCode(CategoryErrors.InvalidId.Code);

            RuleFor(x => x.NewCategoryName)
                .NotEmpty()
                .WithMessage(CategoryErrors.EmptyName.Message)
                .WithErrorCode(CategoryErrors.EmptyName.Code);
        }
    }
}