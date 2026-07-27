namespace SellerPortal.API.DTOs.Product
{
    public class ProductSearchRequest
    {
        public string? ProductName { get; set; }

        public string? SKU { get; set; }

        public int? BrandId { get; set; }

        public int? CategoryId { get; set; }

        public string? Status { get; set; }
    }
}
