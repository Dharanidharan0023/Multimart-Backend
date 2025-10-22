using Microsoft.AspNetCore.Mvc;
using MultiMart2.DTO;
using System.Collections.Generic;
using System.Linq;

namespace MultiMart2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderItemsController : ControllerBase
    {
        // In-memory list to simulate database
        private static readonly List<OrderItemDTO> OrderItems = new List<OrderItemDTO>();
        private static int _nextId = 1;

        // GET: api/orderitems
        [HttpGet]
        public ActionResult<IEnumerable<OrderItemDTO>> GetAll()
        {
            return Ok(OrderItems);
        }

        // GET: api/orderitems/5
        [HttpGet("{id}")]
        public ActionResult<OrderItemDTO> GetById(int id)
        {
            var item = OrderItems.FirstOrDefault(oi => oi.OrderItemId == id);
            if (item == null)
                return NotFound();

            return Ok(item);
        }

        // POST: api/orderitems
        [HttpPost]
        public ActionResult<OrderItemDTO> Create([FromBody] OrderItemDTO orderItemDto)
        {
            if (orderItemDto == null)
                return BadRequest();

            // Auto-generate ID
            orderItemDto.OrderItemId = _nextId++;
            OrderItems.Add(orderItemDto);

            return CreatedAtAction(nameof(GetById), new { id = orderItemDto.OrderItemId }, orderItemDto);
        }

        // PUT: api/orderitems/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] OrderItemDTO orderItemDto)
        {
            if (orderItemDto == null || id != orderItemDto.OrderItemId)
                return BadRequest();

            var existingItem = OrderItems.FirstOrDefault(oi => oi.OrderItemId == id);
            if (existingItem == null)
                return NotFound();

            // Update properties
            existingItem.OrderId = orderItemDto.OrderId;
            existingItem.ProductId = orderItemDto.ProductId;
            existingItem.Quantity = orderItemDto.Quantity;
            existingItem.TotalPrice = orderItemDto.TotalPrice;

            return NoContent();
        }

        // DELETE: api/orderitems/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = OrderItems.FirstOrDefault(oi => oi.OrderItemId == id);
            if (item == null)
                return NotFound();

            OrderItems.Remove(item);
            return NoContent();
        }
    }
}
