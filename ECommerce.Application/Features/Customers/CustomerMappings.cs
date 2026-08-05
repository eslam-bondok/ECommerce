
using ECommerce.Application.Features.Customers.AddNewCustomer;
using ECommerce.Application.Features.Customers.GetCustomer;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Features.Customers
{
    public static class CustomerMappings
    {
        public static AddNewCustomerResponse ToAddNewCustomerResponse(this Customer customer, string email)
        {
            return new AddNewCustomerResponse(customer.CustomerId,
                $"{customer.FirstName} {customer.LastName}", email, customer.Phone,
                $"{customer.Street} - {customer.City} - {customer.PostalCode}", customer.DateOfBirth.ToShortDateString());
        }

        public static GetCustomerResponse ToGetCustomerResponse(this Customer customer, string email)
        {
            return new GetCustomerResponse(customer.CustomerId,
                $"{customer.FirstName} {customer.LastName}", email, customer.Phone,
                $"{customer.Street} - {customer.City} - {customer.PostalCode}", customer.DateOfBirth.ToShortDateString());
        }

        public static IEnumerable<GetCustomerResponse> ToGetAllCustomersResponse(this IEnumerable<Customer> customers)
        {
            var getAllCustomersResponse = customers.Select(customer => new GetCustomerResponse(customer.CustomerId,
                $"{customer.FirstName} {customer.LastName}", customer.User.Email, customer.Phone,
                $"{customer.Street} - {customer.City} - {customer.PostalCode}", customer.DateOfBirth.ToShortDateString()));

            return getAllCustomersResponse;
        }
    }
}