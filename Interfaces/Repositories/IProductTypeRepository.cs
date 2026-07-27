using SellerPortal.API.Models;

namespace SellerPortal.API.Interfaces.Repositories
{
    public interface IProductTypeRepository
    {
        Task<IEnumerable<ProductType>> GetAllAsync();

        Task<ProductType?> GetByIdAsync(int productTypeId);

        Task<ProductType?> GetByAmazonProductTypeAsync(string amazonProductType);

        Task<ProductType> AddAsync(ProductType productType);

        Task<ProductType?> UpdateAsync(ProductType productType);

        Task<bool> DeleteAsync(int productTypeId);
    }
}