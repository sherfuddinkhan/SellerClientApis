using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SellerPortal.API.Models
{
    [Table("ProductPrices")]
    public class ProductPrice
    {
        [Key]
        public int PriceId { get; set; }

        public int ProductId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SellingPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CostPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MRP { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; }

        [StringLength(10)]
        public string Currency { get; set; } = "USD";

        public DateTime EffectiveFrom { get; set; }
    }
}