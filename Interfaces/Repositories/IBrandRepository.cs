using SellerPortal.API.Models;

namespace SellerPortal.API.Interfaces.Repositories
{
    public interface IBrandRepository
    {
        Task<IEnumerable<Brand>> GetAllAsync();

        Task<Brand?> GetByIdAsync(int brandId);

        Task<Brand?> GetByNameAsync(string brandName);

        Task<bool> ExistsAsync(string brandName);

        Task<Brand> AddAsync(Brand brand);

        Task<Brand?> UpdateAsync(Brand brand);

        Task<bool> DeleteAsync(int brandId);
    }
}
