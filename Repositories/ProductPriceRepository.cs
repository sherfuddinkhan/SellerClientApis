using Microsoft.EntityFrameworkCore;
using SellerPortal.API.Data;
using SellerPortal.API.Interfaces.Repositories;
using SellerPortal.API.Models;

namespace SellerPortal.API.Repositories
{
    public class ProductPriceRepository : IProductPriceRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductPriceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ProductPrice?> GetByProductIdAsync(int productId)
        {
            return await _context.ProductPrices
                .FirstOrDefaultAsync(x => x.ProductId == productId);
        }
        public async Task<IEnumerable<ProductPrice>> GetAllAsync()
        {
            return await _context.ProductPrices.ToListAsync();
        }
        public async Task<ProductPrice?> GetByIdAsync(int priceId)
        {
            return await _context.ProductPrices
                .FirstOrDefaultAsync(x => x.PriceId == priceId);
        }

        public async Task<ProductPrice> AddAsync(ProductPrice price)
        {
            _context.ProductPrices.Add(price);

            await _context.SaveChangesAsync();

            return price;
        }

        public async Task<ProductPrice?> UpdateAsync(ProductPrice price)
        {
            var existing = await _context.ProductPrices.FindAsync(price.PriceId);

            if (existing == null)
                return null;

            _context.Entry(existing).CurrentValues.SetValues(price);

            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<bool> DeleteAsync(int priceId)
        {
            var price = await _context.ProductPrices.FindAsync(priceId);

            if (price == null)
                return false;

            _context.ProductPrices.Remove(price);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
