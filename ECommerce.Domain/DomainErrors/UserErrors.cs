
using ECommerce.Domain.Shared;

namespace ECommerce.Domain.DomainErrors
{
    public class UserErrors
    {
        public static readonly Error InvalidId = new("User.InvalidId", "User Id is not valid", ErrorType.Validation);
        public static readonly Error UserNotFound = new("User.NotFound", "User with the specified Id is not found", ErrorType.NotFound);
        public static readonly Error InvalidEmail = new("User.InvalidEmail", "User Email is not valid", ErrorType.Validation);
        public static readonly Error InvalidPassword = new("User.InvalidPassword", "User Password is not valid", ErrorType.Validation);
        public static readonly Error EmptyEmail = new("User.EmptyEmail", "User email cannot be empty", ErrorType.Validation);
        public static readonly Error EmptyPassword = new("User.EmptyPassword", "User password cannot be empty", ErrorType.Validation);
        public static readonly Error EmailAlreadyUsed = new("User.EmailAlreadyUsed", "The provided email is already used by another user", ErrorType.Conflict);
        public static readonly Error IncorrectCredentials = new("User.IncorrectCredentials", "Incorrect Email/Password!", ErrorType.NotFound);
    }
}