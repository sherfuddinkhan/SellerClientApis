namespace SellerPortal.API.Models
{
    public class ProductSupplier
    {
        public int SupplierId { get; set; }

        public int ProductId { get; set; }

        public string SupplierName { get; set; } = string.Empty;

        public string SupplierSKU { get; set; } = string.Empty;

        public decimal PurchasePrice { get; set; }

        public int LeadTimeDays { get; set; }
    }
}
