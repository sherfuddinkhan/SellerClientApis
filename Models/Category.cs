namespace SellerPortal.API.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public int? ParentCategoryId { get; set; }

        public string AmazonProductType { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}
