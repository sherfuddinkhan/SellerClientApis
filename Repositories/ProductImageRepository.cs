using Microsoft.EntityFrameworkCore;
using SellerPortal.API.Data;
using SellerPortal.API.Interfaces.Repositories;
using SellerPortal.API.Models;

namespace SellerPortal.API.Repositories
{
    public class ProductImageRepository : IProductImageRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductImageRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductImage>> GetByProductIdAsync(int productId)
        {
            return await _context.ProductImages
                .Where(x => x.ProductId == productId)
                .ToListAsync();
        }

        public async Task<ProductImage?> GetByIdAsync(int imageId)
        {
            return await _context.ProductImages
                .FirstOrDefaultAsync(x => x.ImageId == imageId);
        }

        public async Task<ProductImage> AddAsync(ProductImage image)
        {
            _context.ProductImages.Add(image);

            await _context.SaveChangesAsync();

            return image;
        }

        public async Task<ProductImage?> UpdateAsync(ProductImage image)
        {
            var existing = await _context.ProductImages.FindAsync(image.ImageId);

            if (existing == null)
                return null;

            _context.Entry(existing).CurrentValues.SetValues(image);

            await _context.SaveChangesAsync();

            return existing;
        }
        public async Task<IEnumerable<ProductImage>> GetAllAsync()
        {
            return await _context.ProductImages.ToListAsync();
        }
        public async Task<bool> DeleteAsync(int imageId)
        {
            var image = await _context.ProductImages.FindAsync(imageId);

            if (image == null)
                return false;

            _context.ProductImages.Remove(image);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
