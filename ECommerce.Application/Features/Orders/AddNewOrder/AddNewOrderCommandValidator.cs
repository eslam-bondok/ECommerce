
using ECommerce.Domain.DomainErrors;
using FluentValidation;

namespace ECommerce.Application.Features.Orders.AddNewOrder
{
    public class AddNewOrderCommandValidator : AbstractValidator<AddNewOrderCommand>
    {
        public AddNewOrderCommandValidator()
        {
            RuleFor(x => x.CustomerId)
                .Must(customerId => customerId > 0)
                .WithMessage(CustomerErrors.InvalidId.Message)
                .WithErrorCode(CustomerErrors.InvalidId.Code);
        }
    }
}