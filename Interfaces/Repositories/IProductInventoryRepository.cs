using SellerPortal.API.Models;

namespace SellerPortal.API.Interfaces.Repositories
{
    public interface IProductInventoryRepository
    {
        Task<IEnumerable<ProductInventory>> GetAllAsync();

        Task<ProductInventory?> GetByIdAsync(int inventoryId);

        Task<ProductInventory?> GetByProductIdAsync(int productId);

        Task<ProductInventory> AddAsync(ProductInventory inventory);

        Task<ProductInventory?> UpdateAsync(ProductInventory inventory);

        Task<bool> DeleteAsync(int inventoryId);
    }
}