namespace InventoryAndOrderManagement.DTO
{
    public class OrderRequestDTO
    {
        public int CustomerId { get; set; }

        public string? Status { get; set; }

        public List<OrderItemRequestDTO> OrderItems { get; set; }
    }
}