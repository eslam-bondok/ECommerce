using ECommerce.Domain.Shared;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{
    [ApiController]
    public class BaseController : ControllerBase
    {
        protected ActionResult HandleFailure(Result result)
        {
            return result.Error.ErrorType switch
            {
                ErrorType.NotFound => NotFound(CreateProblemDetails(result.Error, StatusCodes.Status404NotFound)),
                ErrorType.Validation => BadRequest(CreateProblemDetails(result.Error, StatusCodes.Status400BadRequest)),
                ErrorType.Conflict => Conflict(CreateProblemDetails(result.Error, StatusCodes.Status409Conflict)),
                _ => BadRequest(CreateProblemDetails(result.Error, StatusCodes.Status400BadRequest))
            };
        }

        private ProblemDetails CreateProblemDetails(Error error, int statusCode)
        {
            return new ProblemDetails
            {
                Title = error.Code,
                Detail = error.Message,
                Status = statusCode
            };
        }
    }
}