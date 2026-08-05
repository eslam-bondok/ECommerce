using AutoMapper;
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.IUnitOfWork;
using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.Application.Features.Categories.AddNewCategory
{
    public class AddNewCategoryCommandHandler : IRequestHandler<AddNewCategoryCommand, Result<AddNewCategoryResponse>>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AddNewCategoryCommandHandler(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            this._categoryRepository = categoryRepository;
            this._unitOfWork = unitOfWork;
            this._mapper = mapper;
        }

        public async Task<Result<AddNewCategoryResponse>> Handle(AddNewCategoryCommand request, CancellationToken cancellationToken)
        {
            var categoryDetails = _mapper.Map<CategoryDetails>(request);

            var createCategoryResult = Category.Create(categoryDetails);

            if (createCategoryResult.IsFailure)
                return Result<AddNewCategoryResponse>.Failure(createCategoryResult.Error);

            var category = createCategoryResult.Value;

            _categoryRepository.AddNewCategory(category);

            await _unitOfWork.CommitChangesAsync();

            var response = category.ToAddNewCategoryResponse();

            return Result<AddNewCategoryResponse>.Success(response);
        }
    }
}