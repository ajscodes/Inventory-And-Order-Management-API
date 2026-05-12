using InventoryAndOrderManagement.DTO;
using InventoryAndOrderManagement.Models;
using InventoryOrderAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryAndOrderManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =====================================================
        // GET ALL PRODUCTS
        // =====================================================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.IsActive == true)
                .ToListAsync();

            if (products.Count == 0)
                return NotFound("No products found.");

            var result = products.Select(p => new ProductResponseDTO
            {
                ProductId = p.Id,
                ProductName = p.Name,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name,
                SupplierId = p.SupplierId,
                SupplierName = p.Supplier != null ? p.Supplier.Name : null,
                Description = p.Description,
                UnitPrice = p.Price,
                Quantity = p.Quantity,
                IsActive = p.IsActive
            });

            return Ok(result);
        }

        // =====================================================
        // GET PRODUCT BY ID
        // =====================================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive == true);

            if (product == null)
                return NotFound("Product not found.");

            var result = new ProductResponseDTO
            {
                ProductId = product.Id,
                ProductName = product.Name,
                CategoryId = product.CategoryId,
                CategoryName = product.Category.Name,
                SupplierId = product.SupplierId,
                SupplierName = product.Supplier != null ? product.Supplier.Name : null,
                Description = product.Description,
                UnitPrice = product.Price,
                Quantity = product.Quantity,
                IsActive = product.IsActive
            };

            return Ok(result);
        }

        // =====================================================
        // CREATE PRODUCT
        // =====================================================
        [HttpPost]
        public async Task<IActionResult> Create(ProductRequestDTO request)
        {
            // Check category exists
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == request.CategoryId);

            if (!categoryExists)
                return BadRequest("Invalid category.");

            // Check supplier exists
            if (request.SupplierId != null)
            {
                var supplierExists = await _context.Suppliers
                    .AnyAsync(s => s.Id == request.SupplierId);

                if (!supplierExists)
                    return BadRequest("Invalid supplier.");
            }

            var product = new Product
            {
                Name = request.ProductName,
                Description = request.Description,
                Price = request.UnitPrice,
                Quantity = request.Quantity,
                CategoryId = request.CategoryId,
                SupplierId = request.SupplierId,
                IsActive = true
            };

            await _context.Products.AddAsync(product);

            await _context.SaveChangesAsync();

            return Ok("Product created successfully.");
        }

        // =====================================================
        // UPDATE PRODUCT
        // =====================================================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProductRequestDTO request)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive == true);

            if (product == null)
                return NotFound("Product not found.");

            // Check category exists
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == request.CategoryId);

            if (!categoryExists)
                return BadRequest("Invalid category.");

            // Check supplier exists
            if (request.SupplierId != null)
            {
                var supplierExists = await _context.Suppliers
                    .AnyAsync(s => s.Id == request.SupplierId);

                if (!supplierExists)
                    return BadRequest("Invalid supplier.");
            }

            product.Name = request.ProductName;
            product.Description = request.Description;
            product.Price = request.UnitPrice;
            product.Quantity = request.Quantity;
            product.CategoryId = request.CategoryId;
            product.SupplierId = request.SupplierId;

            await _context.SaveChangesAsync();

            return Ok("Product updated successfully.");
        }

        // =====================================================
        // DELETE PRODUCT (SOFT DELETE)
        // =====================================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive == true);

            if (product == null)
                return NotFound("Product not found.");

            // Soft Delete
            product.IsActive = false;

            await _context.SaveChangesAsync();

            return Ok("Product deleted successfully.");
        }
    }
}