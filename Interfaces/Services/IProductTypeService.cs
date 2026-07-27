using SellerPortal.API.Models;

namespace SellerPortal.API.Interfaces.Services
{
    public interface IProductTypeService
    {
        Task<IEnumerable<ProductType>> GetAllAsync();

        Task<ProductType?> GetByIdAsync(int productTypeId);

        Task<ProductType?> GetByAmazonProductTypeAsync(string amazonProductType);

        Task<ProductType> CreateAsync(ProductType productType);

        Task<ProductType?> UpdateAsync(ProductType productType);

        Task<bool> DeleteAsync(int productTypeId);
    }
}