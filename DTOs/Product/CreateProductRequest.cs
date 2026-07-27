namespace SellerPortal.API.DTOs.Product
{
    public class CreateProductRequest
    {
        public int SellerId { get; set; }

        public string SKU { get; set; } = string.Empty;

        public string ProductName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int BrandId { get; set; }

        public int CategoryId { get; set; }

        public int ProductTypeId { get; set; }

        public string? UPC { get; set; }

        public string? EAN { get; set; }

        public string? ISBN { get; set; }

        public string? ManufacturerPartNumber { get; set; }

        public string? CountryOfOrigin { get; set; }

        public string Status { get; set; } = "Draft";
    }
}
