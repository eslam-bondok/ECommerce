using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Categories.AddNewCategory
{
    public record AddNewCategoryCommand(string CategoryName) : IRequest<Result<AddNewCategoryResponse>>
    {
    }
}