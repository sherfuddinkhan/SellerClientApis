namespace SellerPortal.API.Models
{
    public class ProductTax
    {
        public int TaxId { get; set; }

        public int ProductId { get; set; }

        public string TaxCode { get; set; } = string.Empty;

        public decimal TaxPercentage { get; set; }

        public string HSNCode { get; set; } = string.Empty;
    }
}