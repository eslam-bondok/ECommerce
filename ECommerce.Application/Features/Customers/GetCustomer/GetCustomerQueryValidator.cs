
using ECommerce.Domain.DomainErrors;
using FluentValidation;

namespace ECommerce.Application.Features.Customers.GetCustomer
{
    public class GetCustomerQueryValidator : AbstractValidator<GetCustomerQuery>
    {
        public GetCustomerQueryValidator()
        {
            RuleFor(x => x.CustomerId)
                .Must(customerId => customerId > 0)
                .WithMessage(CustomerErrors.InvalidId.Message)
                .WithErrorCode(CustomerErrors.InvalidId.Code);
        }
    }
}