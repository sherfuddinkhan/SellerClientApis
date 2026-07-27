using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using SellerPortal.API.Data;
using SellerPortal.API.Models;
using Microsoft.EntityFrameworkCore;
using SellerPortal.API.DTOs.Auth;
using SellerPortal.API.Interfaces.Services;

namespace SellerPortal.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;

        public AuthService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> RegisterAsync(RegisterDto model)
        {
            // Check if email already exists
            if (await _context.Users.AnyAsync(x => x.Email == model.Email))
                return false;

            // Create User
            var user = new User
            {
                FullName = model.FullName,
                Email = model.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Mobile = model.Mobile,
                Role = "Seller",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            // Create Seller
            var seller = new Seller
            {
                UserId = user.UserId,
                CompanyName = model.CompanyName,
                GSTIN = model.GSTIN,
                Address = model.Address,
                City = model.City,
                State = model.State,
                Pincode = model.Pincode,
                Phone = model.Mobile,
                Email = model.Email
            };

            _context.Sellers.Add(seller);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<string?> LoginAsync(LoginDto model)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == model.Email);

            if (user == null)
                return null;

            bool valid = BCrypt.Net.BCrypt.Verify(
                model.Password,
                user.PasswordHash);

            if (!valid)
                return null;

            return "LOGIN SUCCESS";
        }
    }
}