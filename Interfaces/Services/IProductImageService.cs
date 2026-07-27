using SellerPortal.API.Models;

namespace SellerPortal.API.Interfaces.Services
{
    public interface IProductImageService
    {
        Task<IEnumerable<ProductImage>> GetAllAsync();

        Task<IEnumerable<ProductImage>> GetByProductIdAsync(int productId);

        Task<ProductImage?> GetByIdAsync(int imageId);

        Task<ProductImage> AddAsync(ProductImage image);

        Task<ProductImage?> UpdateAsync(ProductImage image);

        Task<bool> DeleteAsync(int imageId);
    }
}
