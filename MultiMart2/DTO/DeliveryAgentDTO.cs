namespace MultiMart2.DTO
{
    public class DeliveryAgentDTO
    {
        public int DeliveryAgentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string EmailId { get; set; } = string.Empty;
        public long PhoneNumber { get; set; }

        public string Password { get; set; } = string.Empty;
    }
}
