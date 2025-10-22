using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MultiMart2.DTO;
using MultiMart2.Model;
using MultiMart2.Data;

namespace MultiMart2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public ProductController(ApplicationDbContext context)
        {
            dbContext = context;
        }

        [HttpPost]
        public IActionResult AddProduct([FromBody] ProductDTO productDto)
        {
            if (productDto == null)
                return BadRequest("Invalid product data");

            var category = dbContext.Category.Find(productDto.CategoryId);
            if (category == null)
                return NotFound("Category not found");

            var product = new Product
            {
                Name = productDto.Name,
                Image = productDto.Image,
                Description = productDto.Description,
                Price = productDto.Price,
                StockQuantity = productDto.StockQuantity,
                CategoryId = productDto.CategoryId,
                Category = category,
                OrderItems = new List<OrderItem>(),
                CartItems = new List<CartItem>(),
                Reviews = new List<Review>()
            };

            dbContext.Products.Add(product);
            dbContext.SaveChanges();

            productDto.ProductId = product.ProductId;
            productDto.CategoryName = category.Name;

            return Ok(productDto);
        }

        [HttpGet]
        public IActionResult GetAllProducts()
        {
            var products = dbContext.Products
                .Include(p => p.Category)
                .Select(p => new ProductDTO
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    Image = p.Image,
                    Description = p.Description,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.Name
                })
                .ToList();

            return Ok(products);
        }

        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            var product = dbContext.Products
                .Include(p => p.Category)
                .Where(p => p.ProductId == id)
                .Select(p => new ProductDTO
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    Image = p.Image,
                    Description = p.Description,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.Name
                })
                .FirstOrDefault();

            if (product == null)
                return NotFound("Product not found");

            return Ok(product);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, [FromBody] ProductDTO productDto)
        {
            if (productDto == null)
                return BadRequest("Invalid product data");

            var product = dbContext.Products.Include(p => p.Category).FirstOrDefault(p => p.ProductId == id);
            if (product == null)
                return NotFound("Product not found");

            var category = dbContext.Category.Find(productDto.CategoryId);
            if (category == null)
                return NotFound("Category not found");

            product.Name = productDto.Name;
            product.Image = productDto.Image;
            product.Description = productDto.Description;
            product.Price = productDto.Price;
            product.StockQuantity = productDto.StockQuantity;
            product.CategoryId = productDto.CategoryId;
            product.Category = category;

            dbContext.SaveChanges();

            productDto.ProductId = product.ProductId;
            productDto.CategoryName = category.Name;

            return Ok(productDto);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = dbContext.Products.Find(id);
            if (product == null)
                return NotFound("Product not found");

            dbContext.Products.Remove(product);
            dbContext.SaveChanges();

            return Ok("Product deleted successfully");
        }
    }
}
