
using ECommerce.Domain.DomainErrors;
using FluentValidation;

namespace ECommerce.Application.Features.Categories.AddNewCategory
{
    public class AddNewCategoryValidator : AbstractValidator<AddNewCategoryCommand>
    {
        public AddNewCategoryValidator()
        {
            RuleFor(x => x.CategoryName)
                .NotEmpty()
                .WithMessage(CategoryErrors.EmptyName.Message)
                .WithErrorCode(CategoryErrors.EmptyName.Code);
        }
    }
}