using SellerPortal.API.DTOs.Auth;

namespace SellerPortal.API.Interfaces.Services
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(RegisterDto model);

        Task<string?> LoginAsync(LoginDto model);
    }
}
