using SellerPortal.API.Interfaces.Repositories;
using SellerPortal.API.Interfaces.Services;
using SellerPortal.API.Models;

namespace SellerPortal.API.Services
{
    public class SellerService : ISellerService
    {
        private readonly ISellerRepository _repository;

        public SellerService(ISellerRepository repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<Seller>> GetAllAsync()
            => _repository.GetAllAsync();

        public Task<Seller?> GetByIdAsync(int sellerId)
            => _repository.GetByIdAsync(sellerId);

        public Task<Seller?> GetByUserIdAsync(int userId)
            => _repository.GetByUserIdAsync(userId);

        public Task<Seller?> GetByGSTINAsync(string gstin)
            => _repository.GetByGSTINAsync(gstin);

        public Task<Seller> CreateAsync(Seller seller)
            => _repository.AddAsync(seller);

        public Task<Seller?> UpdateAsync(Seller seller)
            => _repository.UpdateAsync(seller);

        public Task<bool> DeleteAsync(int sellerId)
            => _repository.DeleteAsync(sellerId);
    }
}
