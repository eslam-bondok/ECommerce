
using ECommerce.Domain.Entities;

namespace ECommerce.Application.ShoppingCart.Cart_Item
{
    public class CartItem
    {
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public Product Product { get; set; }
    }
}