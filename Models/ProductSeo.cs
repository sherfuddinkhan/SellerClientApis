namespace SellerPortal.API.Models
{
    public class ProductSeo
    {
        public int SeoId { get; set; }

        public int ProductId { get; set; }

        public string MetaTitle { get; set; } = string.Empty;

        public string MetaKeywords { get; set; } = string.Empty;

        public string MetaDescription { get; set; } = string.Empty;

        public string Slug { get; set; } = string.Empty;
    }
}