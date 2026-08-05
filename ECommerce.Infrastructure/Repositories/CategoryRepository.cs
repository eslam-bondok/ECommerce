
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;
using ECommerce.Infrastructure.AppDBContext;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddNewCategory(Category category)
        {
            _context.Add(category);
        }

        public void UpdateCategory(Category category)
        {
            _context.Update(category);
        }

        public void DeleteCategory(Category category)
        {
            _context.Remove(category);
        }

        public async Task<Category> GetCategoryByIdAsync(int categoryId)
        {
            var category = await _context.Set<Category>().FindAsync(categoryId);

            return category;
        }

        public async Task<Category> GetCategoryByIdWithProductsAsync(int categoryId)
        {
            var category = await _context.Set<Category>()
                .Include(category => category.Products)
                .FirstOrDefaultAsync(category => category.CategoryId == categoryId);

            return category;
        }

        public async Task<bool> DoesCategoryExistAsync(int categoryId)
        {
            return await _context.Set<Category>().AnyAsync(category => category.CategoryId == categoryId);
        }

        public async Task<IEnumerable<Category>> GetAllCategories()
        {
            var categories = await _context.Set<Category>().ToListAsync();

            return categories;
        }
    } 
}