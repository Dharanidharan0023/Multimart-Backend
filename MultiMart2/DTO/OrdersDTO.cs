namespace MultiMart2.DTO
{
    public class OrdersDTO
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public int OrderStatusId { get; set; }
        public int DeliveryAgentId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public string? DeliveryAddress { get; set; }
    }
}
