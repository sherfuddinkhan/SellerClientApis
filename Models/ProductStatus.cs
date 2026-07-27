namespace SellerPortal.API.Models
{
    public class ProductStatus
    {
        public int StatusId { get; set; }

        public int ProductId { get; set; }

        public string Status { get; set; } = string.Empty;

        public string Remarks { get; set; } = string.Empty;

        public DateTime UpdatedOn { get; set; }

        public string UpdatedBy { get; set; } = string.Empty;
    }
}
