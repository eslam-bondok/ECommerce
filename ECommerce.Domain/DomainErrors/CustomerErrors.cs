
using ECommerce.Domain.Shared;

namespace ECommerce.Domain.DomainErrors
{
    public static class CustomerErrors
    {
        public static readonly Error InvalidId = new("Customer.InvalidId", "Customer Id is not valid", ErrorType.Validation);
        public static readonly Error CustomerNotFound = new("Customer.NotFound", "Customer with the specified Id is not found", ErrorType.NotFound);
        public static readonly Error EmptyFirstName = new("Customer.EmptyFirstName", "First name cannot be empty", ErrorType.Validation);
        public static readonly Error EmptyLastName = new("Customer.EmptyLastName", "Last name cannot be empty", ErrorType.Validation);
        public static readonly Error EmptyStreet = new("Customer.EmptyStreet", "Street cannot be empty", ErrorType.Validation);
        public static readonly Error EmptyCity = new("Customer.EmptyCity", "City cannot be empty", ErrorType.Validation);
        public static readonly Error EmptyPhone = new("Customer.EmptyPhone", "Phone cannot be empty", ErrorType.Validation);
        public static readonly Error EmptyPostalCode = new("Customer.EmptyPostalCode", "Postal code cannot be empty", ErrorType.Validation);
        public static readonly Error InvalidPhone = new("Customer.InvalidPhone", "Customer phone is not valid", ErrorType.Validation);
        public static readonly Error InvalidDateOfBirth = new("Customer.InvalidDateOfBirth", "Customer's age should be above 18 years", ErrorType.Validation);
        public static readonly Error InvalidDateFormat = new("Customer.InvalidDateFormat", "Invalid date format", ErrorType.Validation);
    }
}