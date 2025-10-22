using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MultiMart2.Model
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int OrderId { get; set; }
        [ForeignKey("OrderId")]
        public Orders Order { get; set; } = null!;

        [Required]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(50)]
        public string PaymentMethod { get; set; } = null!;  // e.g., Credit Card, UPI, Cash on Delivery

        [Required]
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [MaxLength(100)]
        public string? TransactionId { get; set; }  // Optional for payment gateway transactions

        [Required]
        public string Status { get; set; } = "Pending";  // e.g., Pending, Completed, Failed
    }
}
