using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MultiMart2.Data;
using MultiMart2.DTO;
using MultiMart2.Model;

namespace MultiMart2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderStatusController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public OrderStatusController(ApplicationDbContext context)
        {
            dbContext = context;
        }

        // POST: api/OrderStatus
        [HttpPost]
        public IActionResult AddOrderStatus([FromBody] OrderStatusDTO statusDto)
        {
            if (string.IsNullOrWhiteSpace(statusDto.StatusName))
                return BadRequest("Status name is required");

            var status = new OrderStatus
            {
                StatusName = statusDto.StatusName,
                CreatedAt = DateTime.Now
            };

            dbContext.OrderStatuses.Add(status);
            dbContext.SaveChanges();

            return CreatedAtAction(nameof(GetOrderStatusById), new { id = status.OrderStatusId }, status);
        }

        // GET: api/OrderStatus
        [HttpGet]
        public IActionResult GetAllOrderStatuses()
        {
            var statuses = dbContext.OrderStatuses.ToList();
            return Ok(statuses);
        }

        // GET: api/OrderStatus/{id}
        [HttpGet("{id}")]
        public IActionResult GetOrderStatusById(int id)
        {
            var status = dbContext.OrderStatuses.Find(id);
            if (status == null)
                return NotFound("Order status not found");

            return Ok(status);
        }

        // PUT: api/OrderStatus/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateOrderStatus(int id, [FromBody] OrderStatusDTO statusDto)
        {
            var status = dbContext.OrderStatuses.Find(id);
            if (status == null)
                return NotFound("Order status not found");

            status.StatusName = statusDto.StatusName;
            dbContext.SaveChanges();

            return Ok(status);
        }

        // DELETE: api/OrderStatus/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteOrderStatus(int id)
        {
            var status = dbContext.OrderStatuses.Find(id);
            if (status == null)
                return NotFound("Order status not found");

            dbContext.OrderStatuses.Remove(status);
            dbContext.SaveChanges();

            return Ok("Order status deleted successfully");
        }
    }
}
