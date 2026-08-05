
namespace ECommerce.Domain.Shared
{
    public static class ValidationPatterns
    {
        public static readonly string EmailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
        public static readonly string PasswordPattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&#])[A-Za-z\d@$!%*?&#]{8,}$";
        public static readonly string PhonePattern = @"^01[0125]\d{8}$";
    }
}