using Microsoft.EntityFrameworkCore;
using SellerPortal.API.Data;
using SellerPortal.API.Interfaces.Repositories;
using SellerPortal.API.Models;

namespace SellerPortal.API.Repositories
{
    public class BrandRepository : IBrandRepository
    {
        private readonly ApplicationDbContext _context;

        public BrandRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Brand>> GetAllAsync()
        {
            return await _context.Brands
                .OrderBy(b => b.BrandName)
                .ToListAsync();
        }

        public async Task<Brand?> GetByIdAsync(int brandId)
        {
            return await _context.Brands
                .FirstOrDefaultAsync(b => b.BrandId == brandId);
        }

        public async Task<Brand?> GetByNameAsync(string brandName)
        {
            return await _context.Brands
                .FirstOrDefaultAsync(b => b.BrandName == brandName);
        }

        public async Task<bool> ExistsAsync(string brandName)
        {
            return await _context.Brands
                .AnyAsync(b => b.BrandName == brandName);
        }

        public async Task<Brand> AddAsync(Brand brand)
        {
            _context.Brands.Add(brand);

            await _context.SaveChangesAsync();

            return brand;
        }

        public async Task<Brand?> UpdateAsync(Brand brand)
        {
            var existing = await _context.Brands.FindAsync(brand.BrandId);

            if (existing == null)
                return null;

            _context.Entry(existing).CurrentValues.SetValues(brand);

            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<bool> DeleteAsync(int brandId)
        {
            var brand = await _context.Brands.FindAsync(brandId);

            if (brand == null)
                return false;

            _context.Brands.Remove(brand);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
