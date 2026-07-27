using Microsoft.EntityFrameworkCore;
using SellerPortal.API.Data;
using SellerPortal.API.Interfaces.Repositories;
using SellerPortal.API.Models;

namespace SellerPortal.API.Repositories
{
    public class SellerRepository : ISellerRepository
    {
        private readonly ApplicationDbContext _context;

        public SellerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Seller>> GetAllAsync()
        {
            return await _context.Sellers.ToListAsync();
        }

        public async Task<Seller?> GetByIdAsync(int sellerId)
        {
            return await _context.Sellers
                .FirstOrDefaultAsync(x => x.SellerId == sellerId);
        }

        public async Task<Seller?> GetByUserIdAsync(int userId)
        {
            return await _context.Sellers
                .FirstOrDefaultAsync(x => x.UserId == userId);
        }

        public async Task<Seller?> GetByGSTINAsync(string gstin)
        {
            return await _context.Sellers
                .FirstOrDefaultAsync(x => x.GSTIN == gstin);
        }

        public async Task<Seller> AddAsync(Seller seller)
        {
            _context.Sellers.Add(seller);
            await _context.SaveChangesAsync();

            return seller;
        }

        public async Task<Seller?> UpdateAsync(Seller seller)
        {
            var existing = await _context.Sellers.FindAsync(seller.SellerId);

            if (existing == null)
                return null;

            _context.Entry(existing).CurrentValues.SetValues(seller);

            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<bool> DeleteAsync(int sellerId)
        {
            var seller = await _context.Sellers.FindAsync(sellerId);

            if (seller == null)
                return false;

            _context.Sellers.Remove(seller);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
