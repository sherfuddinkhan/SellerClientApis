using SellerPortal.API.Models;

namespace SellerPortal.API.Interfaces.Repositories
{
    public interface IProductAttributeRepository
    {
        Task<IEnumerable<ProductAttribute>> GetAllAsync();

        Task<IEnumerable<ProductAttribute>> GetByProductIdAsync(int productId);

        Task<ProductAttribute?> GetByIdAsync(int attributeId);

        Task<ProductAttribute> AddAsync(ProductAttribute attribute);

        Task<ProductAttribute?> UpdateAsync(ProductAttribute attribute);

        Task<bool> DeleteAsync(int attributeId);
    }
}
