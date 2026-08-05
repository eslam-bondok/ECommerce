
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.ISoftDeletableInterface;
using ECommerce.Domain.Shared;
using System.IO;
using System.Numerics;

namespace ECommerce.Domain.Entities
{
    public class Customer : ISoftDeletable
    {
        public int CustomerId { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string Phone { get; private set; }
        public string Street { get; private set; }
        public string City { get; private set; }
        public string PostalCode { get; private set; }
        public DateTime DateOfBirth { get; private set; }
        public int UserId { get; private set; }
        public User User { get; private set; }
        public ICollection<Order> Orders { get; }
        public bool IsDeleted { get; set; }

        private Customer() { }

        private Customer(string firstName, string lastName, string phone, string street, string city,
            string postalCode, DateTime dateOfBirth)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Phone = phone;
            this.Street = street;
            this.City = city;
            this.PostalCode = postalCode;
            this.DateOfBirth = dateOfBirth;
        }

        private static Result ValidateCustomerInfo(CustomerDetails customerDetails)
        {
            if (string.IsNullOrEmpty(customerDetails.FirstName))
                return Result.Failure(CustomerErrors.EmptyFirstName);

            if (string.IsNullOrEmpty(customerDetails.LastName))
                return Result.Failure(CustomerErrors.EmptyLastName);

            if(string.IsNullOrEmpty(customerDetails.Phone))
                return Result.Failure(CustomerErrors.EmptyPhone);

            if (string.IsNullOrEmpty(customerDetails.Street))
                return Result.Failure(CustomerErrors.EmptyStreet);

            if (string.IsNullOrEmpty(customerDetails.City))
                return Result.Failure(CustomerErrors.EmptyCity);

            if (string.IsNullOrEmpty(customerDetails.PostalCode))
                return Result.Failure(CustomerErrors.EmptyPostalCode);

            return Result.Success();
        }

        private void UpdateCustomerInfo(CustomerDetails customerDetails)
        {
            this.FirstName = customerDetails.FirstName;
            this.LastName = customerDetails.LastName;
            this.Phone = customerDetails.Phone;
            this.Street = customerDetails.Street;
            this.City = customerDetails.City;
            this.PostalCode = customerDetails.PostalCode;
            this.DateOfBirth = customerDetails.DateOfBirth;
        }

        public static Result<Customer> Create(CustomerDetails customerDetails)
        {
            var validationResult = ValidateCustomerInfo(customerDetails);

            if (validationResult.IsFailure)
                return Result<Customer>.Failure(validationResult.Error);

            var customer = new Customer(customerDetails.FirstName, customerDetails.LastName, customerDetails.Phone,
                customerDetails.Street, customerDetails.City, customerDetails.PostalCode, customerDetails.DateOfBirth);

            return Result<Customer>.Success(customer);
        }

        public Result Update(CustomerDetails customerDetails)
        {
            var validationResult = ValidateCustomerInfo(customerDetails);

            if (validationResult.IsFailure)
                return Result.Failure(validationResult.Error);

            UpdateCustomerInfo(customerDetails);

            return Result.Success();
        }

        public void LinkToUser(User user)
        {
            if (user == null)
                return;

            this.User = user;
            this.UserId = user.UserId;
        }
    }

    public class CustomerDetails
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public DateTime DateOfBirth { get; set; }
    }
}