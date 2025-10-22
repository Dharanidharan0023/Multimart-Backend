using System.ComponentModel.DataAnnotations;

namespace MultiMart2.Model
{
    public class OrderStatus
    {
        [Key]
        public int OrderStatusId { get; set; }

        [Required]
        [MaxLength(100)]
        public string StatusName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
