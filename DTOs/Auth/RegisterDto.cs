namespace SellerPortal.API.DTOs.Auth
{
    public class RegisterDto
    {
        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string Mobile { get; set; } = string.Empty;

        public string CompanyName { get; set; } = string.Empty;

        public string GSTIN { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string State { get; set; } = string.Empty;

        public string Pincode { get; set; } = string.Empty;
    }
}
