using SellerPortal.API.Models;

namespace SellerPortal.API.Interfaces.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();

        Task<Product?> GetProductByIdAsync(int productId);

        Task<Product?> GetProductBySKUAsync(string sku);

        Task<IEnumerable<Product>> SearchProductsAsync(string keyword);

        Task<Product> CreateProductAsync(Product product);

        Task<Product?> UpdateProductAsync(Product product);

        Task<bool> DeleteProductAsync(int productId);
    }
}
