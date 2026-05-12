using InventoryAndOrderManagement.DTO;
using InventoryAndOrderManagement.Models;
using InventoryOrderAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryAndOrderManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SupplierController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================================
        // GET ALL SUPPLIERS
        // ============================================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var suppliers = await _context.Suppliers
                .ToListAsync();

            if (suppliers.Count == 0)
                return NotFound("No suppliers found.");

            var result = suppliers.Select(s => new SupplierResponseDTO
            {
                SupplierId = s.Id,
                SupplierName = s.Name,
                Email = s.Email,
                Phone = s.Phone,
                Address = s.Address
            });

            return Ok(result);
        }

        // ============================================
        // GET SUPPLIER BY ID
        // ============================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.Id == id);

            if (supplier == null)
                return NotFound("Supplier not found.");

            var result = new SupplierResponseDTO
            {
                SupplierId = supplier.Id,
                SupplierName = supplier.Name,
                Email = supplier.Email,
                Phone = supplier.Phone,
                Address = supplier.Address
            };

            return Ok(result);
        }

        // ============================================
        // CREATE SUPPLIER
        // ============================================
        [HttpPost]
        public async Task<IActionResult> Create(SupplierRequestDTO request)
        {
            // Check duplicate supplier name
            var exists = await _context.Suppliers
                .AnyAsync(s => s.Name.ToLower() == request.SupplierName.ToLower());

            if (exists)
                return BadRequest("Supplier already exists.");

            var supplier = new Supplier
            {
                Name = request.SupplierName,
                Email = request.Email,
                Phone = request.Phone,
                Address = request.Address
            };

            await _context.Suppliers.AddAsync(supplier);

            await _context.SaveChangesAsync();

            return Ok("Supplier created successfully.");
        }

        // ============================================
        // UPDATE SUPPLIER
        // ============================================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, SupplierRequestDTO request)
        {
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.Id == id);

            if (supplier == null)
                return NotFound("Supplier not found.");

            // Check duplicate supplier name
            var exists = await _context.Suppliers
                .AnyAsync(s => s.Name.ToLower() == request.SupplierName.ToLower()
                            && s.Id != id);

            if (exists)
                return BadRequest("Supplier name already exists.");

            supplier.Name = request.SupplierName;
            supplier.Email = request.Email;
            supplier.Phone = request.Phone;
            supplier.Address = request.Address;

            await _context.SaveChangesAsync();

            return Ok("Supplier updated successfully.");
        }

        // ============================================
        // DELETE SUPPLIER
        // ============================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var supplier = await _context.Suppliers
                .Include(s => s.Products)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (supplier == null)
                return NotFound("Supplier not found.");

            // Check if supplier has products
            if (supplier.Products != null && supplier.Products.Any())
            {
                return BadRequest("Cannot delete supplier because products exist.");
            }

            _context.Suppliers.Remove(supplier);

            await _context.SaveChangesAsync();

            return Ok("Supplier deleted successfully.");
        }
    }
}