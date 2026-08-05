
using ECommerce.Domain.ISoftDeletableInterface;

namespace ECommerce.Domain.Entities
{
    public class OrderItem : ISoftDeletable
    {
        public int ItemId { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int ProductId { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public Product Product { get; set; }
        public bool IsDeleted { get; set; }
    }
}