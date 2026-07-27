namespace SellerPortal.API.DTOs.Product
{
    public class ProductResponse
    {
        public int ProductId { get; set; }

        public string SKU { get; set; } = string.Empty;

        public string ProductName { get; set; } = string.Empty;

        public string? ASIN { get; set; }

        public string? BrandName { get; set; }

        public string? CategoryName { get; set; }

        public string? ProductTypeName { get; set; }

        public string? Status { get; set; }
    }
}
