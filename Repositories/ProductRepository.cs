using Microsoft.EntityFrameworkCore;
using SellerPortal.API.Data;
using SellerPortal.API.Interfaces.Repositories;
using SellerPortal.API.Models;

namespace SellerPortal.API.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Products
                                 .OrderBy(p => p.ProductName)
                                 .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int productId)
        {
            return await _context.Products
                                 .FirstOrDefaultAsync(p => p.ProductId == productId);
        }

        public async Task<Product?> GetBySKUAsync(string sku)
        {
            return await _context.Products
                                 .FirstOrDefaultAsync(p => p.SKU == sku);
        }

        public async Task<IEnumerable<Product>> SearchAsync(string keyword)
        {
            return await _context.Products
                .Where(p =>
                    p.ProductName.Contains(keyword) ||
                    p.SKU.Contains(keyword))
                .OrderBy(p => p.ProductName)
                .ToListAsync();
        }

        public async Task<bool> ExistsBySKUAsync(string sku)
        {
            return await _context.Products
                                 .AnyAsync(p => p.SKU == sku);
        }

        public async Task<Product> AddAsync(Product product)
        {
            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            return product;
        }

        public async Task<Product?> UpdateAsync(Product product)
        {
            var existingProduct = await _context.Products
                                                .FindAsync(product.ProductId);

            if (existingProduct == null)
                return null;

            _context.Entry(existingProduct)
                    .CurrentValues
                    .SetValues(product);

            await _context.SaveChangesAsync();

            return existingProduct;
        }

        public async Task<bool> DeleteAsync(int productId)
        {
            var product = await _context.Products.FindAsync(productId);

            if (product == null)
                return false;

            _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
