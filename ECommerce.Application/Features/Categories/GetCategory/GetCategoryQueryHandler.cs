
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Categories.GetCategory
{
    public class GetCategoryQueryHandler : IRequestHandler<GetCategoryQuery, Result<GetCategoryResponse>>
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetCategoryQueryHandler(ICategoryRepository categoryRepository)
        {
            this._categoryRepository = categoryRepository;
        }

        public async Task<Result<GetCategoryResponse>> Handle(GetCategoryQuery request, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetCategoryByIdAsync(request.CategoryId);

            if (category == null)
                return Result<GetCategoryResponse>.Failure(CategoryErrors.NotFound);

            var categoryResponse = category.ToGetCategoryResponse();

            return Result<GetCategoryResponse>.Success(categoryResponse);
        }
    }
}