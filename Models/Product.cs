namespace SellerPortal.API.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        public string SKU { get; set; } = string.Empty;

        public string ProductName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int BrandId { get; set; }

        public int CategoryId { get; set; }

        public int ProductTypeId { get; set; }

        public string Barcode { get; set; } = string.Empty;

        public string ManufacturerPartNumber { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime UpdatedDate { get; set; }
    }
}
