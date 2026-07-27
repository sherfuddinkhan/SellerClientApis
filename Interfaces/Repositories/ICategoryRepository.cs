using SellerPortal.API.Models;

namespace SellerPortal.API.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();

        Task<Category?> GetByIdAsync(int categoryId);

        Task<Category?> GetByNameAsync(string categoryName);

        Task<IEnumerable<Category>> GetChildrenAsync(int parentCategoryId);

        Task<bool> ExistsAsync(string categoryName);

        Task<Category> AddAsync(Category category);

        Task<Category?> UpdateAsync(Category category);

        Task<bool> DeleteAsync(int categoryId);
    }
}
