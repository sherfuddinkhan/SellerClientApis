using SellerPortal.API.Models;

namespace SellerPortal.API.Interfaces.Repositories
{
    public interface IProductImageRepository
    {
        Task<IEnumerable<ProductImage>> GetAllAsync();

        Task<IEnumerable<ProductImage>> GetByProductIdAsync(int productId);

        Task<ProductImage?> GetByIdAsync(int imageId);

        Task<ProductImage> AddAsync(ProductImage image);

        Task<ProductImage?> UpdateAsync(ProductImage image);

        Task<bool> DeleteAsync(int imageId);
    }
}