using SellerPortal.API.Models;

namespace SellerPortal.API.Interfaces.Services
{
    public interface IProductAttributeService
    {
        Task<IEnumerable<ProductAttribute>> GetAllAsync();

        Task<IEnumerable<ProductAttribute>> GetByProductIdAsync(int productId);

        Task<ProductAttribute?> GetByIdAsync(int attributeId);

        Task<ProductAttribute> CreateAsync(ProductAttribute attribute);

        Task<ProductAttribute?> UpdateAsync(ProductAttribute attribute);

        Task<bool> DeleteAsync(int attributeId);
    }
}
