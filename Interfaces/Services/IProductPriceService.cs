using SellerPortal.API.Models;

namespace SellerPortal.API.Interfaces.Services
{
    public interface IProductPriceService
    {
        Task<IEnumerable<ProductPrice>> GetAllAsync();

        Task<ProductPrice?> GetByIdAsync(int priceId);

        Task<ProductPrice?> GetByProductIdAsync(int productId);

        Task<ProductPrice> CreateAsync(ProductPrice price);

        Task<ProductPrice?> UpdateAsync(ProductPrice price);

        Task<bool> DeleteAsync(int priceId);
    }
}
