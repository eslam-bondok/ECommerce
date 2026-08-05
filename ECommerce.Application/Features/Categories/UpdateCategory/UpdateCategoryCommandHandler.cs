
using AutoMapper;
using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.IUnitOfWork;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Categories.UpdateCategory
{
    public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, Result>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateCategoryCommandHandler(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            this._categoryRepository = categoryRepository;
            this._unitOfWork = unitOfWork;
            this._mapper = mapper;
        }

        public async Task<Result> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetCategoryByIdAsync(request.CategoryId);

            if (category == null)
                return Result.Failure(CategoryErrors.NotFound);

            var categoryUpdateDetails = _mapper.Map<CategoryDetails>(request);

            category.Update(categoryUpdateDetails);

            _categoryRepository.UpdateCategory(category);

            await _unitOfWork.CommitChangesAsync();

            return Result.Success();
        }
    }
}