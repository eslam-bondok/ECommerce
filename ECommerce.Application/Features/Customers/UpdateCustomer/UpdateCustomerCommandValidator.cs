
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.Shared;
using FluentValidation;
using System.Text.RegularExpressions;

namespace ECommerce.Application.Features.Customers.UpdateCustomer
{
    public class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
    {
        public UpdateCustomerCommandValidator()
        {
            RuleFor(x => x.CustomerId)
                .Must(customerId => customerId > 0)
                .WithMessage(CustomerErrors.InvalidId.Message)
                .WithErrorCode(CustomerErrors.InvalidId.Code);

            RuleFor(x => x.FirstName)
                .NotEmpty()
                .WithMessage(CustomerErrors.EmptyFirstName.Message)
                .WithErrorCode(CustomerErrors.EmptyFirstName.Code);

            RuleFor(x => x.LastName)
                .NotEmpty()
                .WithMessage(CustomerErrors.EmptyLastName.Message)
                .WithErrorCode(CustomerErrors.EmptyLastName.Code);

            RuleFor(x => x.Phone)
                .NotEmpty()
                .WithMessage(CustomerErrors.EmptyPhone.Message)
                .WithErrorCode(CustomerErrors.EmptyPhone.Code);

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage(UserErrors.EmptyEmail.Message)
                .WithErrorCode(UserErrors.EmptyEmail.Code);

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage(UserErrors.EmptyPassword.Message)
                .WithErrorCode(UserErrors.EmptyPassword.Code);

            RuleFor(x => x.Street)
                .NotEmpty()
                .WithMessage(CustomerErrors.EmptyStreet.Message)
                .WithErrorCode(CustomerErrors.EmptyStreet.Code);

            RuleFor(x => x.City)
                .NotEmpty()
                .WithMessage(CustomerErrors.EmptyCity.Message)
                .WithErrorCode(CustomerErrors.EmptyCity.Code);

            RuleFor(x => x.PostalCode)
                .NotEmpty()
                .WithMessage(CustomerErrors.EmptyPostalCode.Message)
                .WithErrorCode(CustomerErrors.EmptyPostalCode.Code);

            RuleFor(x => x.DateOfBirth)
                .Cascade(CascadeMode.Stop)
                .Must(dateOfBirth => DateTime.TryParse(dateOfBirth, out DateTime result))
                .WithMessage(CustomerErrors.InvalidDateFormat.Message)
                .WithErrorCode(CustomerErrors.InvalidDateFormat.Code)
                .Must(dateOfBirth =>
                {
                    DateTime birthDate = DateTime.Parse(dateOfBirth);

                    return birthDate.AddYears(18) <= DateTime.Today;
                })
                .WithMessage(CustomerErrors.InvalidDateOfBirth.Message)
                .WithErrorCode(CustomerErrors.InvalidDateOfBirth.Code);

            RuleFor(x => x.Email)
                .Must(email => Regex.IsMatch(email, ValidationPatterns.EmailPattern))
                .WithMessage(UserErrors.InvalidEmail.Message)
                .WithErrorCode(UserErrors.InvalidEmail.Code);

            RuleFor(x => x.Password)
                .Must(password => Regex.IsMatch(password, ValidationPatterns.PasswordPattern))
                .WithMessage(UserErrors.InvalidPassword.Message)
                .WithErrorCode(UserErrors.InvalidPassword.Code);

            RuleFor(x => x.Phone)
                .Must(phone => Regex.IsMatch(phone, ValidationPatterns.PhonePattern))
                .WithMessage(CustomerErrors.InvalidPhone.Message)
                .WithErrorCode(CustomerErrors.InvalidPhone.Code);
        }
    }
}