using SellerPortal.API.Models;

namespace SellerPortal.API.Interfaces.Repositories
{
    public interface IProductRepository
    {
        // Get All Products
        Task<IEnumerable<Product>> GetAllAsync();

        // Get Product By Id
        Task<Product?> GetByIdAsync(int productId);

        // Get Product By SKU
        Task<Product?> GetBySKUAsync(string sku);

        // Search Products
        Task<IEnumerable<Product>> SearchAsync(string keyword);

        // Check SKU Exists
        Task<bool> ExistsBySKUAsync(string sku);

        // Add Product
        Task<Product> AddAsync(Product product);

        // Update Product
        Task<Product?> UpdateAsync(Product product);

        // Delete Product
        Task<bool> DeleteAsync(int productId);
    }
}
