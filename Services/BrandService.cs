using SellerPortal.API.Interfaces.Repositories;
using SellerPortal.API.Interfaces.Services;
using SellerPortal.API.Models;

namespace SellerPortal.API.Services
{
    public class BrandService : IBrandService
    {
        private readonly IBrandRepository _repository;

        public BrandService(IBrandRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Brand>> GetAllAsync()
            => await _repository.GetAllAsync();

        public async Task<Brand?> GetByIdAsync(int id)
            => await _repository.GetByIdAsync(id);

        public async Task<Brand> AddAsync(Brand brand)
            => await _repository.AddAsync(brand);

        public async Task<Brand?> UpdateAsync(Brand brand)
            => await _repository.UpdateAsync(brand);

        public async Task<bool> DeleteAsync(int id)
            => await _repository.DeleteAsync(id);
    }
}
