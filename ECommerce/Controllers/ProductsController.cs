
using ECommerce.Application.Features.Products.AddNewProduct;
using ECommerce.Application.Features.Products.DeleteProduct;
using ECommerce.Application.Features.Products.GetAllProducts;
using ECommerce.Application.Features.Products.GetProduct;
using ECommerce.Application.Features.Products.GetProductsByCategory;
using ECommerce.Application.Features.Products.UpdateProduct;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{
    [Route("[Controller]")]
    public class ProductsController : BaseController
    {
        private readonly ISender _sender;

        public ProductsController(ISender sender)
        {
            this._sender = sender;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("AddNewProduct", Name = "AddNewProduct")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AddNewProductResponse>> AddNewProduct(AddNewProductCommand command)
        {
            var response = await _sender.Send(command);

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return CreatedAtRoute("GetProductById", new { productId = response.Value.ProductId }, response.Value);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("UpdateProduct", Name = "UpdateProduct")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UpdateProduct(UpdateProductCommand command)
        {
            var response = await _sender.Send(command);

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return NoContent();
        }

        [Authorize(Roles = "Admin,Customer")]
        [HttpGet("{productId}", Name = "GetProductById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<GetProductResponse>> GetProductById(int productId)
        {
            var response = await _sender.Send(new GetProductQuery(productId));

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }

        [Authorize(Roles = "Admin,Customer")]
        [HttpGet("All", Name = "GetAllProducts")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<GetProductResponse>>> GetAllProducts()
        {
            var response = await _sender.Send(new GetAllProductsQuery());

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }

        [Authorize(Roles = "Admin,Customer")]
        [HttpGet("Category/{categoryId}", Name = "GetProductsByCategoryId")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<GetProductResponse>>> GetProductsByCategoryId(int categoryId)
        {
            var response = await _sender.Send(new GetProductsByCategoryQuery(categoryId));

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("Delete/{productId}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult> DeleteProduct(int productId)
        {
            var response = await _sender.Send(new DeleteProductCommand(productId));

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return NoContent();
        }
    }
}