using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MultiMart2.Model
{
    public class CartItem
    {
        [Key]
        public int CartItemId { get; set; }  // Consistent and descriptive primary key name

        [Required]
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; } = null!;  // Non-nullable for clearer EF Core behavior

        [Required]
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product Product { get; set; } = null!;  // Non-nullable

        [Required]
        public int Quantity { get; set; }
    }
}
