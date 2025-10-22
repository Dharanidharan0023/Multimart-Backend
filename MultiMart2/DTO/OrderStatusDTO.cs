namespace MultiMart2.DTO
{
    public class OrderStatusDTO
    {
        public int? Id { get; set; } // Nullable for creation, present for updates/gets

        public string StatusName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
