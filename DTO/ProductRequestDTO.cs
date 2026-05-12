namespace InventoryAndOrderManagement.DTO
{
    public class ProductRequestDTO
    {
        public string ProductName { get; set; }

        public string? Description { get; set; }

        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }

        public int CategoryId { get; set; }

        public int? SupplierId { get; set; }
    }
}