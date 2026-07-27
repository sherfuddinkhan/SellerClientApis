using SellerPortal.API.Models;

namespace SellerPortal.API.Interfaces.Services
{
    public interface IProductInventoryService
    {
        Task<IEnumerable<ProductInventory>> GetAllAsync();

        Task<ProductInventory?> GetByIdAsync(int inventoryId);

        Task<ProductInventory?> GetByProductIdAsync(int productId);

        Task<ProductInventory> CreateAsync(ProductInventory inventory);

        Task<ProductInventory?> UpdateAsync(ProductInventory inventory);

        Task<bool> DeleteAsync(int inventoryId);
    }
}