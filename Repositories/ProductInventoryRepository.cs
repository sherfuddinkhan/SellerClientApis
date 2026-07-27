using Microsoft.EntityFrameworkCore;
using SellerPortal.API.Data;
using SellerPortal.API.Interfaces.Repositories;
using SellerPortal.API.Models;

namespace SellerPortal.API.Repositories
{
    public class ProductInventoryRepository : IProductInventoryRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductInventoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductInventory>> GetAllAsync()
        {
            return await _context.ProductInventories.ToListAsync();
        }

        public async Task<ProductInventory?> GetByIdAsync(int inventoryId)
        {
            return await _context.ProductInventories
                .FirstOrDefaultAsync(x => x.InventoryId == inventoryId);
        }

        public async Task<ProductInventory?> GetByProductIdAsync(int productId)
        {
            return await _context.ProductInventories
                .FirstOrDefaultAsync(x => x.ProductId == productId);
        }

        public async Task<ProductInventory> AddAsync(ProductInventory inventory)
        {
            _context.ProductInventories.Add(inventory);
            await _context.SaveChangesAsync();
            return inventory;
        }

        public async Task<ProductInventory?> UpdateAsync(ProductInventory inventory)
        {
            var existing = await GetByIdAsync(inventory.InventoryId);

            if (existing == null)
                return null;

            existing.QuantityAvailable = inventory.QuantityAvailable;
            existing.ReservedQuantity = inventory.ReservedQuantity;
            existing.ReorderLevel = inventory.ReorderLevel;
            existing.WarehouseLocation = inventory.WarehouseLocation;
            existing.LastUpdated = inventory.LastUpdated;

            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<bool> DeleteAsync(int inventoryId)
        {
            var inventory = await GetByIdAsync(inventoryId);

            if (inventory == null)
                return false;

            _context.ProductInventories.Remove(inventory);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
