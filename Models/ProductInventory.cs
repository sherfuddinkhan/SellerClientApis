namespace SellerPortal.API.Models
{
    public class ProductInventory
    {
        public int InventoryId { get; set; }

        public int ProductId { get; set; }

        public int QuantityAvailable { get; set; }

        public int ReservedQuantity { get; set; }

        public int ReorderLevel { get; set; }

        public string WarehouseLocation { get; set; } = string.Empty;

        public DateTime LastUpdated { get; set; }
    }
}