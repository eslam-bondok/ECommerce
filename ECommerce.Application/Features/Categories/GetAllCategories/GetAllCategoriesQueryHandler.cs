
using ECommerce.Application.Features.Categories.GetCategory;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.Shared;
using MediatR;
using System.ComponentModel;

namespace ECommerce.Application.Features.Categories.GetAllCategories
{
    public class GetAllCategoriesQueryHandler : IRequestHandler<GetAllCategoriesQuery, Result<IEnumerable<GetCategoryResponse>>>
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetAllCategoriesQueryHandler(ICategoryRepository categoryRepository)
        {
            this._categoryRepository = categoryRepository;
        }

        public async Task<Result<IEnumerable<GetCategoryResponse>>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
        {
            var categories = await _categoryRepository.GetAllCategories();

            var categoryResponses = categories.ToGetCategoryResponseList();

            return Result<IEnumerable<GetCategoryResponse>>.Success(categoryResponses);
        }
    }
}