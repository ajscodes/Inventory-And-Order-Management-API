namespace InventoryAndOrderManagement.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public bool IsActive { get; set; }

        // =========================
        // CATEGORY RELATION
        // =========================
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        // =========================
        // SUPPLIER RELATION
        // =========================
        public int? SupplierId { get; set; }

        public Supplier? Supplier { get; set; }
    }
}