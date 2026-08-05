using ECommerce.Application.ShoppingCart.Cart_Item;
using ECommerce.Application.ShoppingCart.IShoppingCartService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class ShoppingCartController : ControllerBase
    {
        private readonly IShoppingCartService _shoppingCartService;

        public ShoppingCartController(IShoppingCartService shoppingCartService)
        {
            this._shoppingCartService = shoppingCartService;
        }

        [Authorize(Roles = "Customer")]
        [HttpPost("AddItem/{customerId}/{productId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> AddToCart(int customerId, int productId)
        {
            await _shoppingCartService.AddToShoppingCartAsync(customerId, productId);

            return Ok();
        }

        [Authorize(Roles = "Customer")]
        [HttpDelete("DeleteItem/{customerId}/{productId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> DeleteFromCart(int customerId, int productId)
        {
            await _shoppingCartService.RemoveFromShoppingCartAsync(customerId, productId);

            return NoContent();
        }

        [Authorize(Roles = "Customer")]
        [HttpDelete("Clear/{customerId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> ClearShoppingCart(int customerId)
        {
            await _shoppingCartService.ClearCustomerCartAsync(customerId);

            return NoContent();
        }

        [Authorize(Roles = "Customer")]
        [HttpGet("{customerId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<CartItemDto>>> GetCustomerCart(int customerId)
        {
            var productsInfo = await _shoppingCartService.GetCartItemDtosAsync(customerId);

            return Ok(productsInfo);
        }
    }
}