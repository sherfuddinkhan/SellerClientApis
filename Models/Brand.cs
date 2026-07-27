namespace SellerPortal.API.Models
{
    public class Brand
    {
        public int BrandId { get; set; }

        public string BrandName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}
