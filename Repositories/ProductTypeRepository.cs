using Microsoft.EntityFrameworkCore;
using SellerPortal.API.Data;
using SellerPortal.API.Interfaces.Repositories;
using SellerPortal.API.Models;

namespace SellerPortal.API.Repositories
{
    public class ProductTypeRepository : IProductTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductType>> GetAllAsync()
        {
            return await _context.ProductTypes.ToListAsync();
        }

        public async Task<ProductType?> GetByIdAsync(int productTypeId)
        {
            return await _context.ProductTypes
                .FirstOrDefaultAsync(x => x.ProductTypeId == productTypeId);
        }

        public async Task<ProductType?> GetByCodeAsync(string amazonProductType)
        {
            return await _context.ProductTypes
                .FirstOrDefaultAsync(x => x.AmazonProductType == amazonProductType);
        }

        public async Task<ProductType> AddAsync(ProductType productType)
        {
            _context.ProductTypes.Add(productType);

            await _context.SaveChangesAsync();

            return productType;
        }
        public async Task<ProductType?> GetByAmazonProductTypeAsync(string amazonProductType)
        {
            return await _context.ProductTypes
                .FirstOrDefaultAsync(x => x.AmazonProductType == amazonProductType);
        }
        public async Task<ProductType?> UpdateAsync(ProductType productType)
        {
            var existing = await _context.ProductTypes
                .FindAsync(productType.ProductTypeId);

            if (existing == null)
                return null;

            existing.ProductTypeName = productType.ProductTypeName;
            existing.AmazonProductType = productType.AmazonProductType;
            existing.Description = productType.Description;
            existing.IsActive = productType.IsActive;
            existing.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<bool> DeleteAsync(int productTypeId)
        {
            var existing = await _context.ProductTypes
                .FindAsync(productTypeId);

            if (existing == null)
                return false;

            _context.ProductTypes.Remove(existing);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}