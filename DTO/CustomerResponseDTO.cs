namespace InventoryAndOrderManagement.DTO
{
    public class CustomerResponseDTO
    {
        public int CustomerId { get; set; }

        public string FullName { get; set; }

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public string? Address { get; set; }
    }
}