using Microsoft.EntityFrameworkCore;
using SellerPortal.API.Data;
using SellerPortal.API.Interfaces.Repositories;
using SellerPortal.API.Models;

namespace SellerPortal.API.Repositories
{
    public class ProductAttributeRepository : IProductAttributeRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductAttributeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductAttribute>> GetAllAsync()
        {
            return await _context.ProductAttributes.ToListAsync();
        }

        public async Task<IEnumerable<ProductAttribute>> GetByProductIdAsync(int productId)
        {
            return await _context.ProductAttributes
                .Where(x => x.ProductId == productId)
                .ToListAsync();
        }

        public async Task<ProductAttribute?> GetByIdAsync(int attributeId)
        {
            return await _context.ProductAttributes.FindAsync(attributeId);
        }

        public async Task<ProductAttribute> AddAsync(ProductAttribute attribute)
        {
            _context.ProductAttributes.Add(attribute);
            await _context.SaveChangesAsync();
            return attribute;
        }

        public async Task<ProductAttribute?> UpdateAsync(ProductAttribute attribute)
        {
            var existing = await _context.ProductAttributes.FindAsync(attribute.AttributeId);

            if (existing == null)
                return null;

            _context.Entry(existing).CurrentValues.SetValues(attribute);

            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<bool> DeleteAsync(int attributeId)
        {
            var attribute = await _context.ProductAttributes.FindAsync(attributeId);

            if (attribute == null)
                return false;

            _context.ProductAttributes.Remove(attribute);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
