
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;
using ECommerce.Infrastructure.AppDBContext;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _context;

        public CustomerRepository(AppDbContext context)
        {
            this._context = context;
        }

        public void AddNewCustomer(Customer customer)
        {
            _context.Add(customer);
        }

        public void UpdateCustomer(Customer customer)
        {
            _context.Update(customer);
        }

        public void DeleteCustomer(Customer customer)
        {
            _context.Remove(customer);
        }

        public async Task<Customer> GetCustomerByIdAsync(int customerId)
        {
            return await _context.Set<Customer>()
                .Include(customer => customer.User)
                .Include(customer => customer.Orders)
                .ThenInclude(order => order.OrderItems)
                .FirstOrDefaultAsync(customer => customer.CustomerId == customerId);
        }

        public async Task<Customer> GetCustomerByUserIdAsync(int userId)
        {
            return await _context.Set<Customer>().Include(customer => customer.User).FirstOrDefaultAsync(customer => customer.UserId == userId);
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _context.Set<Customer>().Include(Customer => Customer.User).ToListAsync();
        }

        public async Task<bool> DoesCustomerExistAsync(int customerId)
        {
            return await _context.Set<Customer>().AnyAsync(customer => customer.CustomerId == customerId);
        }
    }
}