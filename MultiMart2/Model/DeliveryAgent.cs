using System.ComponentModel.DataAnnotations;

namespace MultiMart2.Model
{
    public class DeliveryAgent
    {
        [Key]
        public int DeliveryAgentId { get; set; }  // Unified primary key property name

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
    }
}
