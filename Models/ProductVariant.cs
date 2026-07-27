namespace SellerPortal.API.Models
{
    public class ProductVariant
    {
        public int VariantId { get; set; }

        public int ProductId { get; set; }

        public string VariantSKU { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public string Size { get; set; } = string.Empty;

        public string Style { get; set; } = string.Empty;

        public bool IsDefault { get; set; }
    }
}