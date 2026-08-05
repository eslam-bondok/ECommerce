
using ECommerce.Domain.DomainErrors;
using FluentValidation;

namespace ECommerce.Application.Features.Customers.DeleteCustomer
{
    public class DeleteCustomerCommandValidator : AbstractValidator<DeleteCustomerCommand>
    {
        public DeleteCustomerCommandValidator()
        {
            RuleFor(x => x.CustomerId)
                .Must(customerId => customerId > 0)
                .WithMessage(CustomerErrors.InvalidId.Message)
                .WithErrorCode(CustomerErrors.InvalidId.Code);
        }
    }
}