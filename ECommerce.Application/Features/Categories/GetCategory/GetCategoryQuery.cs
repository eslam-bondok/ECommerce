using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Categories.GetCategory
{
    public record GetCategoryQuery(int CategoryId) : IRequest<Result<GetCategoryResponse>>
    {
        
    }
}