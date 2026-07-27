namespace SellerPortal.API.Models
{
    public class ProductAttribute
    {
        public int AttributeId { get; set; }

        public int ProductId { get; set; }

        public string AttributeName { get; set; } = string.Empty;

        public string AttributeValue { get; set; } = string.Empty;
    }
}
