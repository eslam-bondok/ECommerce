
namespace ECommerce.Application.Features.Customers.AddNewCustomer
{
    public record AddNewCustomerResponse(int CustomerId, string FullName, string Email, string Phone, string Address, string DateOfBirth)
    {
    }
}