using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Categories.UpdateCategory
{
    public record UpdateCategoryCommand(int CategoryId, string NewCategoryName) : IRequest<Result>
    {
    }
}
