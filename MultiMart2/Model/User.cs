using System.ComponentModel.DataAnnotations;

namespace MultiMart2.Model
{
    public class User
     
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public string Username { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;

        [Required]
        public string EmailId { get; set; } = null!;

        [Required]
        public long PhoneNumber { get; set; }

        [Required]
        public string DeliveryAddress { get; set; } = null!;

        // Navigation properties
        public ICollection<Orders> CustomerOrders { get; set; } = new List<Orders>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();

        // Computed property for role
        public string Role => Username?.Contains("admin", StringComparison.OrdinalIgnoreCase) == true
            ? "Admin"
            : "Customer";
    }
}
