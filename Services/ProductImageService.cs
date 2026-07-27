using SellerPortal.API.Interfaces.Repositories;
using SellerPortal.API.Interfaces.Services;
using SellerPortal.API.Models;

namespace SellerPortal.API.Services
{
    public class ProductImageService : IProductImageService
    {
        private readonly IProductImageRepository _repository;

        public ProductImageService(IProductImageRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ProductImage>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<IEnumerable<ProductImage>> GetByProductIdAsync(int productId)
        {
            return await _repository.GetByProductIdAsync(productId);
        }

        public async Task<ProductImage?> GetByIdAsync(int imageId)
        {
            return await _repository.GetByIdAsync(imageId);
        }

        public async Task<ProductImage> AddAsync(ProductImage image)
        {
            return await _repository.AddAsync(image);
        }

        public async Task<ProductImage?> UpdateAsync(ProductImage image)
        {
            return await _repository.UpdateAsync(image);
        }

        public async Task<bool> DeleteAsync(int imageId)
        {
            return await _repository.DeleteAsync(imageId);
        }
    }
}
