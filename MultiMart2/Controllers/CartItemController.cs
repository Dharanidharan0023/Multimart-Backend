using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MultiMart2.Data;
using MultiMart2.DTO;
using MultiMart2.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MultiMart2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartItemController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public CartItemController(ApplicationDbContext context)
        {
            _dbContext = context;
        }

        // POST: api/CartItem
        [HttpPost]
        //[Authorize]
        public async Task<IActionResult> AddCartItem([FromBody] CartItemDTO cartItemDto)
        {
            if (cartItemDto == null) return BadRequest("Invalid cart item data");

            var user = await _dbContext.Users.FindAsync(cartItemDto.UserId);
            var product = await _dbContext.Products.FindAsync(cartItemDto.ProductId);

            if (user == null) return NotFound("User not found");
            if (product == null) return NotFound("Product not found");

            var existingItem = await _dbContext.CartItems
                .FirstOrDefaultAsync(c => c.UserId == cartItemDto.UserId && c.ProductId == cartItemDto.ProductId);

            if (existingItem != null)
            {
                existingItem.Quantity += cartItemDto.Quantity;
            }
            else
            {
                var cartItem = new CartItem
                {
                    UserId = cartItemDto.UserId,
                    ProductId = cartItemDto.ProductId,
                    Quantity = cartItemDto.Quantity
                };

                await _dbContext.CartItems.AddAsync(cartItem);
            }

            await _dbContext.SaveChangesAsync();

            return Ok(new { message = "Cart item added or updated successfully." });
        }
        // GET: api/CartItem/user/{userId}
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetCartItemsByUserId(int userId)
        {
            var items = await _dbContext.CartItems
                .Where(c => c.UserId == userId)
                .Include(c => c.Product)
                .Select(c => new
                {
                    c.CartItemId,
                    c.ProductId,
                    productName = c.Product.Name,
                    productImage = c.Product.Image,
                    quantity = c.Quantity,
                    totalPrice = c.Quantity * c.Product.Price
                })
                .ToListAsync();

            if (items == null || items.Count == 0)
                return NotFound("No cart items found for this user");

            return Ok(items);
        }


        // GET: api/CartItem
        [HttpGet]
        //[Authorize]
        public async Task<IActionResult> GetAllCartItems()
        {
            var items = await _dbContext.CartItems
                .Include(c => c.User)
                .Include(c => c.Product)
                .ToListAsync();

            return Ok(items);
        }

        // GET: api/CartItem/{id}
        [HttpGet("{id}")]
        //[Authorize]
        public async Task<IActionResult> GetCartItemById(int id)
        {
            var item = await _dbContext.CartItems
                .Include(c => c.User)
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.CartItemId == id);

            if (item == null) return NotFound("Cart item not found");

            return Ok(item);
        }

        // PUT: api/CartItem/{id}
        [HttpPut("{id}")]
        //[Authorize]
        public async Task<IActionResult> UpdateCartItem(int id, [FromBody] CartItemDTO cartItemDto)
        {
            var item = await _dbContext.CartItems.FindAsync(id);
            if (item == null) return NotFound("Cart item not found");

            item.Quantity = cartItemDto.Quantity;
            await _dbContext.SaveChangesAsync();

            return Ok(new { message = "Cart item updated successfully.", item });
        }

        // DELETE: api/CartItem/{id}
        [HttpDelete("{id}")]
        //[Authorize]
        public async Task<IActionResult> DeleteCartItem(int id)
        {
            var item = await _dbContext.CartItems.FindAsync(id);
            if (item == null) return NotFound("Cart item not found");

            _dbContext.CartItems.Remove(item);
            await _dbContext.SaveChangesAsync();

            return Ok(new { message = "Cart item deleted successfully." });
        }

        // POST: api/CartItem/sync-cart
        [HttpPost("sync-cart")]
        //[Authorize]
        public async Task<IActionResult> SyncCart([FromBody] List<CartItemDTO> cartItems)
        {
            if (cartItems == null || cartItems.Count == 0)
                return BadRequest("No cart items provided");

            int userId = cartItems.First().UserId;

            var user = await _dbContext.Users.FindAsync(userId);
            if (user == null) return NotFound("User not found");

            var existingCartItems = _dbContext.CartItems.Where(c => c.UserId == userId);
            _dbContext.CartItems.RemoveRange(existingCartItems);

            foreach (var item in cartItems)
            {
                var product = await _dbContext.Products.FindAsync(item.ProductId);
                if (product != null && item.Quantity > 0)
                {
                    var cartItem = new CartItem
                    {
                        UserId = item.UserId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity
                    };
                    await _dbContext.CartItems.AddAsync(cartItem);
                }
            }

            await _dbContext.SaveChangesAsync();

            return Ok(new { message = "Cart synced successfully!" });
        }
    }
}
