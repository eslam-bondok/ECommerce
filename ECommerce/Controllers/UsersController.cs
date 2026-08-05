using ECommerce.Application.Features.Users;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{
    [Route("[controller]")]
    public class UsersController : BaseController
    {
        private readonly ISender _sender;

        public UsersController(ISender sender)
        {
            this._sender = sender;
        }

        [HttpPost("Auth", Name = "AuthenticateUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<string>> Authenticate(LoginCommand command)
        {
            var response = await _sender.Send(command);

            if(response.IsFailure)
            {
                return HandleFailure(response);
            }

            return Ok(response.Value);
        }
    }
}