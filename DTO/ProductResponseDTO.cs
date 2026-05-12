namespace InventoryAndOrderManagement.DTO
{
    public class ProductResponseDTO
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public string? Description { get; set; }

        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }

        public int CategoryId { get; set; }

        public string CategoryName { get; set; }

        public int? SupplierId { get; set; }

        public string? SupplierName { get; set; }

        public bool IsActive { get; set; }
    }
}