using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MultiMart2.Data;
using MultiMart2.DTO;
using MultiMart2.Model;

namespace MultiMart2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeliveryAgentController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public DeliveryAgentController(ApplicationDbContext context)
        {
            dbContext = context;
        }

        // POST: api/DeliveryAgent
        [HttpPost]
        public IActionResult AddDeliveryAgent([FromBody] DeliveryAgentDTO agentDto)
        {
            if (agentDto == null) return BadRequest("Invalid delivery agent data");

            var agent = new DeliveryAgent
            {
                Name = agentDto.Name,
                Username = agentDto.Username,
                Password = agentDto.Password, // Reminder: Password hashing should be applied in production.
                EmailId = agentDto.EmailId,
                PhoneNumber = agentDto.PhoneNumber
            };

            dbContext.DeliveryAgents.Add(agent);
            dbContext.SaveChanges();

            return CreatedAtAction(nameof(GetDeliveryAgentById), new { id = agent.DeliveryAgentId }, agent);
        }

        // GET: api/DeliveryAgent
        [HttpGet]
        public IActionResult GetAllDeliveryAgents()
        {
            var agents = dbContext.DeliveryAgents.ToList();
            return Ok(agents);
        }

        // GET: api/DeliveryAgent/{id}
        [HttpGet("{id}")]
        public IActionResult GetDeliveryAgentById(int id)
        {
            var agent = dbContext.DeliveryAgents.Find(id);
            if (agent == null) return NotFound("Delivery agent not found");

            return Ok(agent);
        }

        // PUT: api/DeliveryAgent/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateDeliveryAgent(int id, [FromBody] DeliveryAgentDTO agentDto)
        {
            var agent = dbContext.DeliveryAgents.Find(id);
            if (agent == null) return NotFound("Delivery agent not found");

            agent.Name = agentDto.Name;
            agent.Username = agentDto.Username;
            agent.Password = agentDto.Password;
            agent.EmailId = agentDto.EmailId;
            agent.PhoneNumber = agentDto.PhoneNumber;

            dbContext.SaveChanges();

            return Ok(agent);
        }

        // DELETE: api/DeliveryAgent/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteDeliveryAgent(int id)
        {
            var agent = dbContext.DeliveryAgents.Find(id);
            if (agent == null) return NotFound("Delivery agent not found");

            dbContext.DeliveryAgents.Remove(agent);
            dbContext.SaveChanges();

            return Ok("Delivery agent deleted successfully");
        }
    }
}
