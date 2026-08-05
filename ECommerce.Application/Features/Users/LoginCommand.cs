
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Users
{
    public record LoginCommand(string Email, string Password) : IRequest<Result<string>>
    {

    }
}