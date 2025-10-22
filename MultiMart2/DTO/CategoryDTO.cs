namespace MultiMart2.DTO
{
    public class CategoryDTO
    {
        public int? CategoryId { get; set; }  // Nullable to allow create without Id
        public required string Name { get; set; }
        public required string Description { get; set; }
    }
}
