using InventoryAndOrderManagement.DTO;
using InventoryAndOrderManagement.Models;
using InventoryOrderAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryAndOrderManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================================
        // GET ALL CATEGORIES
        // ============================================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _context.Categories
                .ToListAsync();

            if (categories.Count == 0)
                return NotFound("No categories found.");

            var result = categories.Select(c => new CategoryResponseDTO
            {
                CategoryId = c.Id,
                CategoryName = c.Name,
                Description = c.Description
            });

            return Ok(result);
        }

        // ============================================
        // GET CATEGORY BY ID
        // ============================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound("Category not found.");

            var result = new CategoryResponseDTO
            {
                CategoryId = category.Id,
                CategoryName = category.Name,
                Description = category.Description
            };

            return Ok(result);
        }

        // ============================================
        // CREATE CATEGORY
        // ============================================
        [HttpPost]
        public async Task<IActionResult> Create(CategoryRequestDTO request)
        {
            // Check duplicate category name
            var exists = await _context.Categories
                .AnyAsync(c => c.Name.ToLower() == request.CategoryName.ToLower());

            if (exists)
                return BadRequest("Category already exists.");

            var category = new Category
            {
                Name = request.CategoryName,
                Description = request.Description
            };

            await _context.Categories.AddAsync(category);

            await _context.SaveChangesAsync();

            return Ok("Category created successfully.");
        }

        // ============================================
        // UPDATE CATEGORY
        // ============================================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CategoryRequestDTO request)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound("Category not found.");

            // Check duplicate name
            var exists = await _context.Categories
                .AnyAsync(c => c.Name.ToLower() == request.CategoryName.ToLower()
                            && c.Id != id);

            if (exists)
                return BadRequest("Category name already exists.");

            category.Name = request.CategoryName;
            category.Description = request.Description;

            await _context.SaveChangesAsync();

            return Ok("Category updated successfully.");
        }

        // ============================================
        // DELETE CATEGORY
        // ============================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound("Category not found.");

            // Check if products exist in category
            if (category.Products != null && category.Products.Any())
            {
                return BadRequest("Cannot delete category because products exist.");
            }

            _context.Categories.Remove(category);

            await _context.SaveChangesAsync();

            return Ok("Category deleted successfully.");
        }
    }
}