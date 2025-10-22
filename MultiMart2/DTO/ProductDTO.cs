namespace MultiMart2.DTO
{
    public class ProductDTO
    {
        public int? ProductId { get; set; }  // Nullable for Add or Update

        public required string Name { get; set; }
        public required string Image { get; set; }
        public required string Description { get; set; }
        public long Price { get; set; }  // Matches Product model

        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }

        public required string CategoryName { get; set; }  // Only used for display/response
    }
}
