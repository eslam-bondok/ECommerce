
namespace ECommerce.Application.Features.Customers.GetCustomer
{
    public record GetCustomerResponse(int CustomerId, string FullName, string Email, string Phone, string Address, string DateOfBirth)
    {

    }
}