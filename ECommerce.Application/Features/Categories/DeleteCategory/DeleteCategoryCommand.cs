
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Categories.DeleteCategory
{
    public record DeleteCategoryCommand(int CategoryId) : IRequest<Result>
    {
    }
}