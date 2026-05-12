using InventoryAndOrderManagement.DTO;
using InventoryAndOrderManagement.Models;
using InventoryOrderAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryAndOrderManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CustomerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================================
        // GET ALL CUSTOMERS
        // ============================================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _context.Customers
                .ToListAsync();

            if (customers.Count == 0)
                return NotFound("No customers found.");

            var result = customers.Select(c => new CustomerResponseDTO
            {
                CustomerId = c.Id,
                FullName = c.Name,
                Email = c.Email,
                Phone = c.Phone,
                Address = c.Address
            });

            return Ok(result);
        }

        // ============================================
        // GET CUSTOMER BY ID
        // ============================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Id == id);

            if (customer == null)
                return NotFound("Customer not found.");

            var result = new CustomerResponseDTO
            {
                CustomerId = customer.Id,
                FullName = customer.Name,
                Email = customer.Email,
                Phone = customer.Phone,
                Address = customer.Address
            };

            return Ok(result);
        }

        // ============================================
        // CREATE CUSTOMER
        // ============================================
        [HttpPost]
        public async Task<IActionResult> Create(CustomerRequestDTO request)
        {
            // Check duplicate email
            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                var emailExists = await _context.Customers
                    .AnyAsync(c => c.Email == request.Email);

                if (emailExists)
                    return BadRequest("Email already exists.");
            }

            var customer = new Customer
            {
                Name = request.FullName,
                Email = request.Email,
                Phone = request.Phone,
                Address = request.Address
            };

            await _context.Customers.AddAsync(customer);

            await _context.SaveChangesAsync();

            return Ok("Customer created successfully.");
        }

        // ============================================
        // UPDATE CUSTOMER
        // ============================================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CustomerRequestDTO request)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Id == id);

            if (customer == null)
                return NotFound("Customer not found.");

            // Check duplicate email
            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                var emailExists = await _context.Customers
                    .AnyAsync(c => c.Email == request.Email
                                && c.Id != id);

                if (emailExists)
                    return BadRequest("Email already exists.");
            }

            customer.Name = request.FullName;
            customer.Email = request.Email;
            customer.Phone = request.Phone;
            customer.Address = request.Address;

            await _context.SaveChangesAsync();

            return Ok("Customer updated successfully.");
        }

        // ============================================
        // DELETE CUSTOMER
        // ============================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers
                .Include(c => c.Orders)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (customer == null)
                return NotFound("Customer not found.");

            // Check if customer has orders
            if (customer.Orders != null && customer.Orders.Any())
            {
                return BadRequest("Cannot delete customer because orders exist.");
            }

            _context.Customers.Remove(customer);

            await _context.SaveChangesAsync();

            return Ok("Customer deleted successfully.");
        }
    }
}