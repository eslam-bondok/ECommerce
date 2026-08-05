
using ECommerce.Domain.DomainErrors;
using FluentValidation;

namespace ECommerce.Application.Features.Categories.DeleteCategory
{
    public class DeleteCategoryCommandValidator : AbstractValidator<DeleteCategoryCommand>
    {
        public DeleteCategoryCommandValidator()
        {
            RuleFor(x => x.CategoryId)
                .Must(x => x > 0)
                .WithMessage(CategoryErrors.InvalidId.Message)
                .WithErrorCode(CategoryErrors.InvalidId.Code);
        }
    }
}
