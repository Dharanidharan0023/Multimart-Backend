namespace MultiMart2.DTO
{
    public class CreateOrderDTO
    {
        public int UserId { get; set; }
        public string DeliveryAddress { get; set; } = string.Empty;

        public List<OrderItemCreateDTO> Items { get; set; } = new List<OrderItemCreateDTO>();
    }

    public class OrderItemCreateDTO
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
