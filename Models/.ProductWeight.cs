namespace SellerPortal.API.Models
{
    public class ProductWeight
    {
        public int WeightId { get; set; }

        public int ProductId { get; set; }

        public decimal Weight { get; set; }

        public string Unit { get; set; } = "kg";
    }
}
