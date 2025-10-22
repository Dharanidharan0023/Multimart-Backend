using System.ComponentModel.DataAnnotations;

namespace MultiMart2.Model
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [MaxLength(255)]
        public string? Description { get; set; }

        // Navigation property: One category can have many products
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
