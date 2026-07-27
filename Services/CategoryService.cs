using SellerPortal.API.Interfaces.Repositories;
using SellerPortal.API.Interfaces.Services;
using SellerPortal.API.Models;

namespace SellerPortal.API.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;

        public CategoryService(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
            => await _repository.GetAllAsync();

        public async Task<Category?> GetByIdAsync(int id)
            => await _repository.GetByIdAsync(id);

        public async Task<Category> AddAsync(Category category)
            => await _repository.AddAsync(category);

        public async Task<Category?> UpdateAsync(Category category)
            => await _repository.UpdateAsync(category);

        public async Task<bool> DeleteAsync(int id)
            => await _repository.DeleteAsync(id);
    }
}
