using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MultiMart2.Data;
using MultiMart2.DTO;
using MultiMart2.Model;
using System.Collections.Generic;
using System.Linq;

namespace MultiMart2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public CategoryController(ApplicationDbContext context)
        {
            dbContext = context;
        }

        // POST: api/Category
        [HttpPost]
        public IActionResult AddCategory([FromBody] CategoryDTO? categoryDto) // mark nullable since it can be null
        {
            if (categoryDto == null)
                return BadRequest("Category data is required");

            if (string.IsNullOrWhiteSpace(categoryDto.Name))
                return BadRequest("Category name is required");

            var category = new Category
            {
                Name = categoryDto.Name,
                Description = categoryDto.Description,
            };

            dbContext.Category.Add(category);
            dbContext.SaveChanges();

            // categoryDto is not null here — use null-forgiving operator !
            categoryDto!.CategoryId = category.CategoryId;
            return CreatedAtAction(nameof(GetCategoryById), new { id = category.CategoryId }, categoryDto);
        }

        // GET: api/Category
        [HttpGet]
        public IActionResult GetAllCategories()
        {
            var categories = dbContext.Category
                .AsNoTracking()
                .Select(c => new CategoryDTO
                {
                    CategoryId = c.CategoryId,
                    Name = c.Name,
                    Description = c.Description
                }).ToList();

            return Ok(categories);
        }

        // GET: api/Category/{id}
        [HttpGet("{id}")]
        public IActionResult GetCategoryById(int id)
        {
            var category = dbContext.Category
                .AsNoTracking()
                .Where(c => c.CategoryId == id)
                .Select(c => new CategoryDTO
                {
                    CategoryId = c.CategoryId,
                    Name = c.Name,
                    Description = c.Description
                }).FirstOrDefault();

            if (category == null)
                return NotFound("Category not found");

            return Ok(category);
        }

        // PUT: api/Category/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateCategory(int id, [FromBody] CategoryDTO? categoryDto)
        {
            if (categoryDto == null)
                return BadRequest("Category data is required");

            var category = dbContext.Category.Find(id);
            if (category == null)
                return NotFound("Category not found");

            if (string.IsNullOrWhiteSpace(categoryDto.Name))
                return BadRequest("Category name is required");

            category.Name = categoryDto.Name;
            category.Description = categoryDto.Description;

            dbContext.SaveChanges();

            categoryDto!.CategoryId = category.CategoryId;
            return Ok(categoryDto);
        }

        // DELETE: api/Category/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteCategory(int id)
        {
            var category = dbContext.Category.Find(id);
            if (category == null)
                return NotFound("Category not found");

            dbContext.Category.Remove(category);
            dbContext.SaveChanges();

            return Ok("Category deleted successfully");
        }
    }
}
