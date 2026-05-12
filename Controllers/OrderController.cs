using InventoryAndOrderManagement.DTO;
using InventoryAndOrderManagement.Models;
using InventoryOrderAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryAndOrderManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================================
        // GET ALL ORDERS
        // ============================================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product!)
                .ToListAsync();

            if (orders.Count == 0)
                return NotFound("No orders found.");

            var result = orders.Select(o => new OrderResponseDTO
            {
                OrderId = o.Id,
                CustomerId = o.CustomerId,
                CustomerName = o.Customer != null ? o.Customer.Name : "",
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Status = o.Status,

                OrderItems = o.OrderItems.Select(oi => new OrderItemResponseDTO
                {
                    OrderItemId = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product != null ? oi.Product.Name : "",
                    Quantity = oi.Quantity,
                    Price = oi.Price,
                    Total = oi.Total
                }).ToList()
            });

            return Ok(result);
        }

        // ============================================
        // GET ORDER BY ID
        // ============================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product!)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound("Order not found.");

            var result = new OrderResponseDTO
            {
                OrderId = order.Id,
                CustomerId = order.CustomerId,
                CustomerName = order.Customer != null ? order.Customer.Name : "",
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status,

                OrderItems = order.OrderItems.Select(oi => new OrderItemResponseDTO
                {
                    OrderItemId = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product != null ? oi.Product.Name : "",
                    Quantity = oi.Quantity,
                    Price = oi.Price,
                    Total = oi.Total
                }).ToList()
            };

            return Ok(result);
        }

        // ============================================
        // CREATE ORDER
        // ============================================
        [HttpPost]
        public async Task<IActionResult> Create(OrderRequestDTO request)
        {
            // Check customer exists
            var customerExists = await _context.Customers
                .AnyAsync(c => c.Id == request.CustomerId);

            if (!customerExists)
                return BadRequest("Invalid customer.");

            if (request.OrderItems == null || !request.OrderItems.Any())
                return BadRequest("Order items required.");

            decimal totalAmount = 0;

            // Create order object
            var order = new Order
            {
                CustomerId = request.CustomerId,
                OrderDate = DateTime.Now,
                Status = "Pending"
            };

            await _context.Orders.AddAsync(order);

            await _context.SaveChangesAsync();

            // Add order items
            foreach (var item in request.OrderItems)
            {
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.Id == item.ProductId
                                           && p.IsActive == true);

                if (product == null)
                    return BadRequest($"Product ID {item.ProductId} not found.");

                // Check stock
                if (product.Quantity < item.Quantity)
                    return BadRequest($"Insufficient stock for product: {product.Name}");

                decimal itemTotal = item.Quantity * product.Price;

                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    Price = product.Price,
                    Total = itemTotal
                };

                await _context.OrderItems.AddAsync(orderItem);

                // Reduce stock
                product.Quantity -= item.Quantity;

                totalAmount += itemTotal;
            }

            // Update total amount
            order.TotalAmount = totalAmount;

            await _context.SaveChangesAsync();

            return Ok("Order created successfully.");
        }

        // ============================================
        // UPDATE ORDER STATUS
        // ============================================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStatus(int id, OrderRequestDTO request)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound("Order not found.");

            order.Status = request.Status;

            await _context.SaveChangesAsync();

            return Ok("Order status updated successfully.");
        }

        // ============================================
        // DELETE ORDER
        // ============================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound("Order not found.");

            // Restore product quantity
            foreach (var item in order.OrderItems)
            {
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.Id == item.ProductId);

                if (product != null)
                {
                    product.Quantity += item.Quantity;
                }
            }

            _context.OrderItems.RemoveRange(order.OrderItems);

            _context.Orders.Remove(order);

            await _context.SaveChangesAsync();

            return Ok("Order deleted successfully.");
        }
    }
}