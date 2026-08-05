
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;
using ECommerce.Infrastructure.AppDBContext;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            this._context = context;
        }

        public void AddNewProduct(Product product)
        {
            _context.Add(product);
        }

        public void UpdateProduct(Product product)
        {
            _context.Update(product);
        }

        public void DeleteProduct(Product product)
        {
            _context.Remove(product);
        }

        public async Task<Product> GetProductByIdAsync(int productId)
        {
            return await _context.Set<Product>()
                .Include(product => product.Category)
                .FirstOrDefaultAsync(product => product.ProductId == productId);
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _context.Set<Product>().Include(product => product.Category).ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryIdAsync(int categoryId)
        {
            return await _context.Set<Product>()
                .Where(product => product.CategoryId == categoryId)
                .Include(product => product.Category)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsWithIdsAsync(IEnumerable<int> productIds)
        {
            var products = await _context.Set<Product>()
                .Where(product => productIds.Contains(product.ProductId)).ToListAsync();

            return products;
        }
    }
}