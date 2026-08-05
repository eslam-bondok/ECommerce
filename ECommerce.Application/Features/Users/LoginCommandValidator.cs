
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.Shared;
using FluentValidation;
using System.Text.RegularExpressions;

namespace ECommerce.Application.Features.Users
{
    public class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage(UserErrors.EmptyEmail.Message)
                .WithErrorCode(UserErrors.EmptyEmail.Code);

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage(UserErrors.EmptyPassword.Message)
                .WithErrorCode(UserErrors.EmptyPassword.Code);

            RuleFor(x => x.Email)
                .Must(email => Regex.IsMatch(email, ValidationPatterns.EmailPattern))
                .WithMessage(UserErrors.InvalidEmail.Message)
                .WithErrorCode(UserErrors.InvalidEmail.Code);

            RuleFor(x => x.Password)
                .Must(password => Regex.IsMatch(password, ValidationPatterns.PasswordPattern))
                .WithMessage(UserErrors.InvalidPassword.Message)
                .WithErrorCode(UserErrors.InvalidPassword.Code);
        }
    }
}