using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MultiMart2.Data;
using MultiMart2.DTO;
using MultiMart2.Model;

namespace MultiMart2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public UserController(ApplicationDbContext context)
        {
            dbContext = context;
        }

        // POST: api/User
        [HttpPost]
        public IActionResult AddUser([FromBody] UserDTO userDto)
        {
            if (userDto == null) return BadRequest("Invalid user data");

            var user = new User
            {
                Name = userDto.Name,
                Username = userDto.Username,
                Password = userDto.Password, // Reminder: Hash in production
                EmailId = userDto.EmailId,
                PhoneNumber = userDto.PhoneNumber,
                DeliveryAddress = userDto.DeliveryAddress
            };

            dbContext.Users.Add(user);
            dbContext.SaveChanges();

            return CreatedAtAction(nameof(GetUserById), new { id = user.UserId }, user);
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDTO login)
        {
            if (login == null || string.IsNullOrWhiteSpace(login.Username) || string.IsNullOrWhiteSpace(login.Password))
                return BadRequest("Username and password are required");

            var user = dbContext.Users
                .FirstOrDefault(u => u.Username == login.Username && u.Password == login.Password);

            if (user == null)
                return Unauthorized("Invalid credentials");

            return Ok(new
            {
                Message = "Login successful",
                user.UserId,
                user.Username,
               
            });
        }


        // GET: api/User
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var users = dbContext.Users.ToList();
            return Ok(users);
        }

        // GET: api/User/{id}
        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            var user = dbContext.Users.Find(id);
            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }

        // GET: api/User/role/{id}
        [HttpGet("role/{id}")]
        public IActionResult GetUserRoleById(int id)
        {
            var user = dbContext.Users.Find(id);
            if (user == null)
                return NotFound("User not found");

            var role = user.Username.Contains("admin", StringComparison.OrdinalIgnoreCase) ? "Admin" : "Customer";
            return Ok(new { user.UserId, user.Username, Role = role });
        }

        // PUT: api/User/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] UserDTO userDto)
        {
            if (userDto == null) return BadRequest("Invalid user data");

            var user = dbContext.Users.Find(id);
            if (user == null) return NotFound("User not found");

            user.Name = userDto.Name;
            user.Username = userDto.Username;
            user.Password = userDto.Password; // Again, handle hashing
            user.EmailId = userDto.EmailId;
            user.PhoneNumber = userDto.PhoneNumber;
            user.DeliveryAddress = userDto.DeliveryAddress;

            dbContext.SaveChanges();
            return Ok(user);
        }

        // DELETE: api/User/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = dbContext.Users.Find(id);
            if (user == null) return NotFound("User not found");

            dbContext.Users.Remove(user);
            dbContext.SaveChanges();
            return Ok("User deleted successfully");
        }
    }
}
