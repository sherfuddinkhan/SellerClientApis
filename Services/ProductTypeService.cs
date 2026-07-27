using SellerPortal.API.Interfaces.Repositories;
using SellerPortal.API.Interfaces.Services;
using SellerPortal.API.Models;

namespace SellerPortal.API.Services
{
    public class ProductTypeService : IProductTypeService
    {
        private readonly IProductTypeRepository _repository;

        public ProductTypeService(IProductTypeRepository repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<ProductType>> GetAllAsync()
            => _repository.GetAllAsync();

        public Task<ProductType?> GetByIdAsync(int productTypeId)
            => _repository.GetByIdAsync(productTypeId);

        public Task<ProductType?> GetByAmazonProductTypeAsync(string amazonProductType)
            => _repository.GetByAmazonProductTypeAsync(amazonProductType);

        public Task<ProductType> CreateAsync(ProductType productType)
            => _repository.AddAsync(productType);

        public Task<ProductType?> UpdateAsync(ProductType productType)
            => _repository.UpdateAsync(productType);

        public Task<bool> DeleteAsync(int productTypeId)
            => _repository.DeleteAsync(productTypeId);
    }
}