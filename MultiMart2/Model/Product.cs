using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MultiMart2.Model
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        public required string Name { get; set; }
        public required string Image { get; set; }
        public required string Description { get; set; }
        public long Price { get; set; }

        public int StockQuantity { get; set; }

        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public required Category Category { get; set; }

        public required ICollection<OrderItem> OrderItems { get; set; }
        public required ICollection<CartItem> CartItems { get; set; }
        public required ICollection<Review> Reviews { get; set; }
    }
}
