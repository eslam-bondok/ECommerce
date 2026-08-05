
using ECommerce.Domain.DomainErrors;
using FluentValidation;

namespace ECommerce.Application.Features.Orders.GetOrdersByCustomerAndStatus
{
    public class GetOrdersByCustomerAndStatusQueryValidator : AbstractValidator<GetOrdersByCustomerAndStatusQuery>
    {
        public GetOrdersByCustomerAndStatusQueryValidator()
        {
            RuleFor(x => x.CustomerID)
                .Must(customerId => customerId > 0)
                .WithMessage(CustomerErrors.InvalidId.Message)
                .WithErrorCode(CustomerErrors.InvalidId.Code);
        }
    }
}