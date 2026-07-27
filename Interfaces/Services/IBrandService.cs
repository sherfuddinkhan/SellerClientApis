using SellerPortal.API.Models;

namespace SellerPortal.API.Interfaces.Services
{
    public interface IBrandService
    {
        Task<IEnumerable<Brand>> GetAllAsync();

        Task<Brand?> GetByIdAsync(int id);

        Task<Brand> AddAsync(Brand brand);

        Task<Brand?> UpdateAsync(Brand brand);

        Task<bool> DeleteAsync(int id);
    }
}
