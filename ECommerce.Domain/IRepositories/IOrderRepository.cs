
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;

namespace ECommerce.Domain.IRepositories
{
    public interface IOrderRepository
    {
        void AddNewOrder(Order order);
        void UpdateOrder(Order order);
        void DeleteOrder(Order order);
        void DeleteOrders(IEnumerable<Order> orders);
        Task<Order> GetOrderByIdAsync(int orderId);
        Task<IEnumerable<Order>> GetAllOrdersAsync();
        Task<IEnumerable<Order>> GetOrdersByCustomerIdAsync(int customerId);
        Task<bool> DoesOrderExistAsync(int orderId);
        Task<IEnumerable<Order>> GetAllOrdersByStatusAsync(OrderStatus orderStatus);
        Task<IEnumerable<Order>> GetOrdersByCustomerIdAndStatusAsync(int customerId, OrderStatus orderStatus);
    }
}