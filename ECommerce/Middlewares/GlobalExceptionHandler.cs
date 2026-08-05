using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Middlewares
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILoggerFactory _loggerFactory;
        public GlobalExceptionHandler(ILoggerFactory loggerFactory)
        {
            this._loggerFactory = loggerFactory;
        }

        private ProblemDetails GetValidationErrorDetails(ValidationException exception)
        {
            var validationError = exception.Errors.FirstOrDefault()!;

            return new ProblemDetails
            {
                Title = validationError.ErrorCode,
                Detail = validationError.ErrorMessage,
                Status = StatusCodes.Status400BadRequest
            };
        }

        private ProblemDetails GetInternalServerErrorDetails()
        {
            return new ProblemDetails
            {
                Title = "Internal Server Error",
                Detail = "Error : Internal Server Error",
                Status = StatusCodes.Status500InternalServerError
            };
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            ProblemDetails problemDetails;

            int statusCode;

            if (exception is ValidationException ex)
            {
                statusCode = StatusCodes.Status400BadRequest;

                problemDetails = GetValidationErrorDetails(ex);
            }
            else
            {
                statusCode = StatusCodes.Status500InternalServerError;

                problemDetails = GetInternalServerErrorDetails();

                _loggerFactory.CreateLogger(this.GetType()).Log(LogLevel.Error, exception, exception.Message);
            }

            httpContext.Response.StatusCode = statusCode;

            await httpContext.Response.WriteAsJsonAsync(problemDetails);

            return true;
        }
    }
}