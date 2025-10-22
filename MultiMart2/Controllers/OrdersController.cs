using Microsoft.AspNetCore.Mvc;
using MultiMart2.DTO;
using System.Collections.Generic;
using System.Linq;

namespace MultiMart2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        // In-memory list to simulate database, replace with actual data store
        private static readonly List<OrdersDTO> Orders = new List<OrdersDTO>();
        private static int _nextId = 1;

        // GET: api/orders
        [HttpGet]
        public ActionResult<IEnumerable<OrdersDTO>> GetAll()
        {
            return Ok(Orders);
        }

        // GET: api/orders/5
        [HttpGet("{id}")]
        public ActionResult<OrdersDTO> GetById(int id)
        {
            var order = Orders.FirstOrDefault(o => o.OrderId == id);
            if (order == null)
                return NotFound();

            return Ok(order);
        }

        // POST: api/orders
        [HttpPost]
        public ActionResult<OrdersDTO> Create([FromBody] OrdersDTO orderDto)
        {
            orderDto.OrderId = _nextId++;
            Orders.Add(orderDto);

            return CreatedAtAction(nameof(GetById), new { id = orderDto.OrderId }, orderDto);
        }

        // PUT: api/orders/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] OrdersDTO orderDto)
        {
            var existingOrder = Orders.FirstOrDefault(o => o.OrderId == id);
            if (existingOrder == null)
                return NotFound();

            // Update properties
            existingOrder.UserId = orderDto.UserId;
            existingOrder.OrderStatusId = orderDto.OrderStatusId;
            existingOrder.DeliveryAgentId = orderDto.DeliveryAgentId;
            existingOrder.OrderDate = orderDto.OrderDate;
            existingOrder.TotalPrice = orderDto.TotalPrice;
            existingOrder.DeliveryAddress = orderDto.DeliveryAddress;

            return NoContent();
        }

        // DELETE: api/orders/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var order = Orders.FirstOrDefault(o => o.OrderId == id);
            if (order == null)
                return NotFound();

            Orders.Remove(order);
            return NoContent();
        }
    }
}
    