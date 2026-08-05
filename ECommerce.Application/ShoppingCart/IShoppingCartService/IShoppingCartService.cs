
using ECommerce;
using ECommerce.Application;
using ECommerce.Application.ShoppingCart;
using ECommerce.Application.ShoppingCart.Cart_Item;
using ECommerce.Application.ShoppingCart.IShoppingCartService;

namespace ECommerce.Application.ShoppingCart.IShoppingCartService
{
    public interface IShoppingCartService
    {
        Task AddToShoppingCartAsync(int customerId, int productId);
        Task RemoveFromShoppingCartAsync(int customerId, int productId);
        Task<IEnumerable<CartItem>> GetCartItemsAsync(int customerId);
        Task<IEnumerable<CartItemDto>> GetCartItemDtosAsync(int customerID);
        Task ClearCustomerCartAsync(int customerId);
        Task<bool> DoesCustomerHaveCartItemsAsync(int customerId);
    }
}