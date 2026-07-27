using SellerPortal.API.Models;

namespace SellerPortal.API.Interfaces.Repositories
{
    public interface IProductPriceRepository
    {
        Task<IEnumerable<ProductPrice>> GetAllAsync();

        Task<ProductPrice?> GetByIdAsync(int priceId);

        Task<ProductPrice?> GetByProductIdAsync(int productId);

        Task<ProductPrice> AddAsync(ProductPrice price);

        Task<ProductPrice?> UpdateAsync(ProductPrice price);

        Task<bool> DeleteAsync(int priceId);
    }
}