using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MultiMart2.Model
{
    public class OrderItem
    {
        [Key]
        public int OrderItemId { get; set; }  // Prefer explicit and consistent primary key naming

        [Required]
        public int OrderId { get; set; }
        [ForeignKey("OrderId")]
        public Orders Order { get; set; } = null!;

        [Required]
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product Product { get; set; } = null!;

        [Required]
        public int Quantity { get; set; }

        [Required]
        public decimal TotalPrice { get; set; }
    }
}
