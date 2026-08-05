
using ECommerce.Domain.Entities;

namespace ECommerce.Domain.IRepositories
{
    public interface ICategoryRepository
    {
        void AddNewCategory(Category category);
        void UpdateCategory(Category category);
        void DeleteCategory(Category category);
        Task<Category> GetCategoryByIdAsync(int categoryId);
        Task<Category> GetCategoryByIdWithProductsAsync(int categoryId);
        Task<bool> DoesCategoryExistAsync(int categoryId);
        Task<IEnumerable<Category>> GetAllCategories();
    }
}