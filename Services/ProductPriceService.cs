using SellerPortal.API.Interfaces.Repositories;
using SellerPortal.API.Interfaces.Services;
using SellerPortal.API.Models;

namespace SellerPortal.API.Services
{
    public class ProductPriceService : IProductPriceService
    {
        private readonly IProductPriceRepository _repository;

        public ProductPriceService(IProductPriceRepository repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<ProductPrice>> GetAllAsync()
            => _repository.GetAllAsync();

        public Task<ProductPrice?> GetByIdAsync(int priceId)
            => _repository.GetByIdAsync(priceId);

        public Task<ProductPrice?> GetByProductIdAsync(int productId)
            => _repository.GetByProductIdAsync(productId);

        public Task<ProductPrice> CreateAsync(ProductPrice price)
            => _repository.AddAsync(price);

        public Task<ProductPrice?> UpdateAsync(ProductPrice price)
            => _repository.UpdateAsync(price);

        public Task<bool> DeleteAsync(int priceId)
            => _repository.DeleteAsync(priceId);
    }
}