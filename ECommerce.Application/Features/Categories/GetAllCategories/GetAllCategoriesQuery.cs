
using ECommerce.Application.Features.Categories.GetCategory;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Categories.GetAllCategories
{
    public record GetAllCategoriesQuery : IRequest<Result<IEnumerable<GetCategoryResponse>>>
    {
    }
}