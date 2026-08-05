using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.IRepositories;
using ECommerce.Infrastructure.AppDBContext;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;
        
        public OrderRepository(AppDbContext context)
        {
            this._context = context;
        }

        public void AddNewOrder(Order order)
        {
            _context.Add(order);
        }

        public void UpdateOrder(Order order)
        {
            _context.Update(order);
        }

        public void DeleteOrder(Order order)
        {
            _context.Remove(order);
        }

        public void DeleteOrders(IEnumerable<Order> orders)
        {
            _context.RemoveRange(orders);
        }

        public async Task<Order> GetOrderByIdAsync(int orderId)
        {
            return await _context.Set<Order>()
                .Include(order => order.OrderItems)
                .ThenInclude(orderItem => orderItem.Product)
                .FirstOrDefaultAsync(order => order.OrderId == orderId);
        }

        public async Task<bool> DoesOrderExistAsync(int orderId)
        {
            return await _context.Set<Order>().AnyAsync(order => order.OrderId == orderId);
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
        {
            return await _context.Set<Order>()
                .Include(order => order.OrderItems)
                .ThenInclude(orderItem => orderItem.Product)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetOrdersByCustomerIdAsync(int customerId)
        {
            return await _context
                .Set<Order>()
                .Include(order => order.OrderItems)
                .ThenInclude(orderItem => orderItem.Product)
                .Where(order => order.CustomerId == customerId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetAllOrdersByStatusAsync(OrderStatus orderStatus)
        {
            return await _context.Set<Order>()
                .Include(order => order.OrderItems)
                .ThenInclude(orderItem => orderItem.Product)
                .Where(order => order.OrderStatus == orderStatus)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetOrdersByCustomerIdAndStatusAsync(int customerId, OrderStatus orderStatus)
        {
            return await _context.Set<Order>()
                .Include(order => order.OrderItems)
                .ThenInclude(orderItem => orderItem.Product)
                .Where(order => order.CustomerId == customerId && order.OrderStatus == orderStatus)
                .ToListAsync();
        }
    } 
}