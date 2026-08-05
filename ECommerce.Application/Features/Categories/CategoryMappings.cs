
using ECommerce.Application.Features.Categories.AddNewCategory;
using ECommerce.Application.Features.Categories.GetCategory;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Features.Categories
{
    public static class CategoryMappings
    {
        public static AddNewCategoryResponse ToAddNewCategoryResponse(this Category category)
        {
            return new AddNewCategoryResponse(category.CategoryId, category.Name);
        }

        public static GetCategoryResponse ToGetCategoryResponse(this Category category)
        {
            return new GetCategoryResponse(category.CategoryId, category.Name);
        }

        public static IEnumerable<GetCategoryResponse> ToGetCategoryResponseList(this IEnumerable<Category> categories)
        {
            return categories
                .Select(category => new GetCategoryResponse(category.CategoryId, category.Name))
                .ToList();
        }
    }
}