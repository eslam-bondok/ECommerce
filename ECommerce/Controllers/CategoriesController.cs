using ECommerce.Application.Features.Categories.AddNewCategory;
using ECommerce.Application.Features.Categories.DeleteCategory;
using ECommerce.Application.Features.Categories.GetAllCategories;
using ECommerce.Application.Features.Categories.GetCategory;
using ECommerce.Application.Features.Categories.UpdateCategory;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{
    [Route("[Controller]")]
    public class CategoriesController : BaseController
    {
        private readonly ISender _sender;

        public CategoriesController(ISender sender)
        {
            this._sender = sender;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("AddNewCategory")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AddNewCategoryResponse>> AddNewCategory(AddNewCategoryCommand command)
        {
           var response = await _sender.Send(command);

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return CreatedAtRoute("GetCategoryById", new { categoryId = response.Value.CategoryId}, response.Value);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("UpdateCategory")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UpdateCategory(UpdateCategoryCommand command)
        {
            var response = await _sender.Send(command);

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("Delete/{categoryId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> DeleteCategory(int categoryId)
        {
            var response = await _sender.Send(new DeleteCategoryCommand(categoryId));

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return NoContent();
        }

        [Authorize]
        [HttpGet("{categoryId}", Name = "GetCategoryById")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<GetCategoryResponse>> GetCategoryById(int categoryId)
        {
            var response = await _sender.Send(new GetCategoryQuery(categoryId));

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }

        [Authorize]
        [HttpGet("All", Name = "GetAllCategories")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<GetCategoryResponse>>> GetAllCategories()
        {
            var response = await _sender.Send(new GetAllCategoriesQuery());

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }
    }
}