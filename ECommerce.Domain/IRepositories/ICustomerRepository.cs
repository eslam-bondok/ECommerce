
using ECommerce.Domain.Entities;
using System.Threading.Tasks.Sources;

namespace ECommerce.Domain.IRepositories
{
    public interface ICustomerRepository
    {
        void AddNewCustomer(Customer customer);
        void UpdateCustomer(Customer customer);
        void DeleteCustomer(Customer customer);
        Task<Customer> GetCustomerByIdAsync(int customerId);
        Task<Customer> GetCustomerByUserIdAsync(int userId);
        Task<IEnumerable<Customer>> GetAllCustomersAsync();
        Task<bool> DoesCustomerExistAsync(int customerId);
    }
}