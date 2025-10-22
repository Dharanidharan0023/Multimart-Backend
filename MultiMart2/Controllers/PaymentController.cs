using Microsoft.AspNetCore.Mvc;
using MultiMart2.DTO;
using System.Collections.Generic;
using System.Linq;

namespace MultiMart2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        // In-memory list to simulate database
        private static readonly List<PaymentDTO> Payments = new List<PaymentDTO>();
        private static int _nextId = 1;

        // GET: api/payments
        [HttpGet]
        public ActionResult<IEnumerable<PaymentDTO>> GetAll()
        {
            return Ok(Payments);
        }

        // GET: api/payments/5
        [HttpGet("{id}")]
        public ActionResult<PaymentDTO> GetById(int id)
        {
            var payment = Payments.FirstOrDefault(p => p.PaymentId == id);
            if (payment == null)
                return NotFound();

            return Ok(payment);
        }

        // POST: api/payments
        [HttpPost]
        public ActionResult<PaymentDTO> Create([FromBody] PaymentDTO paymentDto)
        {
            if (paymentDto == null)
                return BadRequest();

            // Auto-generate PaymentId
            paymentDto.PaymentId = _nextId++;
            Payments.Add(paymentDto);

            return CreatedAtAction(nameof(GetById), new { id = paymentDto.PaymentId }, paymentDto);
        }

        // PUT: api/payments/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] PaymentDTO paymentDto)
        {
            if (paymentDto == null || id != paymentDto.PaymentId)
                return BadRequest();

            var existingPayment = Payments.FirstOrDefault(p => p.PaymentId == id);
            if (existingPayment == null)
                return NotFound();

            // Update fields
            existingPayment.OrderId = paymentDto.OrderId;
            existingPayment.Amount = paymentDto.Amount;
            existingPayment.PaymentMethod = paymentDto.PaymentMethod;
            existingPayment.PaymentDate = paymentDto.PaymentDate;
            existingPayment.TransactionId = paymentDto.TransactionId;
            existingPayment.Status = paymentDto.Status;

            return NoContent();
        }

        // DELETE: api/payments/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var payment = Payments.FirstOrDefault(p => p.PaymentId == id);
            if (payment == null)
                return NotFound();

            Payments.Remove(payment);
            return NoContent();
        }
    }
}
