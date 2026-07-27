using SellerPortal.API.Interfaces.Repositories;
using SellerPortal.API.Interfaces.Services;
using SellerPortal.API.Models;

namespace SellerPortal.API.Services
{
    public class ProductAttributeService : IProductAttributeService
    {
        private readonly IProductAttributeRepository _repository;

        public ProductAttributeService(IProductAttributeRepository repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<ProductAttribute>> GetAllAsync()
            => _repository.GetAllAsync();

        public Task<IEnumerable<ProductAttribute>> GetByProductIdAsync(int productId)
            => _repository.GetByProductIdAsync(productId);

        public Task<ProductAttribute?> GetByIdAsync(int attributeId)
            => _repository.GetByIdAsync(attributeId);

        public Task<ProductAttribute> CreateAsync(ProductAttribute attribute)
            => _repository.AddAsync(attribute);

        public Task<ProductAttribute?> UpdateAsync(ProductAttribute attribute)
            => _repository.UpdateAsync(attribute);

        public Task<bool> DeleteAsync(int attributeId)
            => _repository.DeleteAsync(attributeId);
    }
}
