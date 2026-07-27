namespace SellerPortal.API.Models
{
    public class ProductDimension
    {
        public int DimensionId { get; set; }

        public int ProductId { get; set; }

        public decimal Length { get; set; }

        public decimal Width { get; set; }

        public decimal Height { get; set; }

        public string Unit { get; set; } = "cm";
    }
}
