using SellerPortal.API.Models;

namespace SellerPortal.API.Interfaces.Repositories
{
    public interface ISellerRepository
    {
        Task<IEnumerable<Seller>> GetAllAsync();

        Task<Seller?> GetByIdAsync(int sellerId);

        Task<Seller?> GetByUserIdAsync(int userId);

        Task<Seller?> GetByGSTINAsync(string gstin);

        Task<Seller> AddAsync(Seller seller);

        Task<Seller?> UpdateAsync(Seller seller);

        Task<bool> DeleteAsync(int sellerId);
    }
}