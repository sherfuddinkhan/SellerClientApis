using SellerPortal.API.Interfaces.Repositories;
using SellerPortal.API.Interfaces.Services;
using SellerPortal.API.Models;

namespace SellerPortal.API.Services
{
    public class ProductInventoryService : IProductInventoryService
    {
        private readonly IProductInventoryRepository _repository;

        public ProductInventoryService(IProductInventoryRepository repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<ProductInventory>> GetAllAsync()
            => _repository.GetAllAsync();

        public Task<ProductInventory?> GetByIdAsync(int inventoryId)
            => _repository.GetByIdAsync(inventoryId);

        public Task<ProductInventory?> GetByProductIdAsync(int productId)
            => _repository.GetByProductIdAsync(productId);

        public Task<ProductInventory> CreateAsync(ProductInventory inventory)
            => _repository.AddAsync(inventory);

        public Task<ProductInventory?> UpdateAsync(ProductInventory inventory)
            => _repository.UpdateAsync(inventory);

        public Task<bool> DeleteAsync(int inventoryId)
            => _repository.DeleteAsync(inventoryId);
    }
}
