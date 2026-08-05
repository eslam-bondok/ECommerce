
using ECommerce.Domain.Entities;

namespace ECommerce.Domain.IRepositories
{
    public interface IProductRepository
    { 
        void AddNewProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProduct(Product product);
        Task<Product> GetProductByIdAsync(int productId);
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<IEnumerable<Product>> GetProductsByCategoryIdAsync(int categoryId);
        Task<IEnumerable<Product>> GetProductsWithIdsAsync(IEnumerable<int> productIds);
    }
}