
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.Enums;
using ECommerce.Domain.ISoftDeletableInterface;
using ECommerce.Domain.Shared;
using System.Text.RegularExpressions;

namespace ECommerce.Domain.Entities
{
    public class User : ISoftDeletable
    {
        public int UserId { get; private set; }
        public string Email { get; private set; }
        public string Password { get; private set; }
        public Role RoleId { get; private set; } = Role.Customer;
        public UserRole UserRole { get; }
        public bool IsDeleted { get; set; }
        private User() { }

        private User(string email, string password)
        {
            this.Email = email;
            this.Password = password;
        }

        public bool IsAdmin()
        {
            return RoleId == Role.Admin;
        }

        private static Result ValidateUserDetails(UserDetails userDetails)
        {
            if (string.IsNullOrEmpty(userDetails.Email))
                return Result.Failure(UserErrors.EmptyEmail);

            if (string.IsNullOrEmpty(userDetails.Password))
                return Result.Failure(UserErrors.EmptyPassword);

            return Result.Success();
        }

        private static User GetNewUser(UserDetails userDetails)
        {
            var user = new User(userDetails.Email, userDetails.Password);

            user.RoleId = Role.Customer;

            return user;
        }

        private void UpdateUserInfo(UserDetails userDetails)
        {
            this.Email = userDetails.Email;
            this.Password = userDetails.Password;
        }

        public static Result<User> Create(UserDetails userDetails)
        {
            var validationResult = ValidateUserDetails(userDetails);

            if (validationResult.IsFailure)
                return Result<User>.Failure(validationResult.Error);

            var user = GetNewUser(userDetails);

            return Result<User>.Success(user);
        }

        public Result Update(UserDetails userDetails)
        {
            var validationResult = ValidateUserDetails(userDetails);

            if (validationResult.IsFailure)
                return Result.Failure(validationResult.Error);

            UpdateUserInfo(userDetails);

            return Result.Success();
        }
    }

    public class UserDetails
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}