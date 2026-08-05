using ECommerce.Domain.DomainErrors;
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;
using ECommerce.Domain.ISoftDeletableInterface;
using ECommerce.Domain.IUnitOfWork;
using ECommerce.Domain.Shared;
using MediatR;
using System.Security.AccessControl;

namespace ECommerce.Application.Features.Categories.DeleteCategory
{
    internal class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, Result>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteCategoryCommandHandler(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
        {
            this._categoryRepository = categoryRepository;
            this._unitOfWork = unitOfWork;
        }

        private void RemoveCategoryInfo(Category category)
        {
            ((ISoftDeletable)category).Delete();

            if (category.Products == null || !category.Products.Any())
                return;

            foreach (var product in category.Products)
            {
                ((ISoftDeletable)product).Delete();
            }
        }

        public async Task<Result> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetCategoryByIdWithProductsAsync(request.CategoryId);

            if (category == null)
                return Result.Failure(CategoryErrors.NotFound);

            RemoveCategoryInfo(category);

            await _unitOfWork.CommitChangesAsync();

            return Result.Success();
        }
    }
}