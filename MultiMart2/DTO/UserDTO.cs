namespace MultiMart2.DTO
{
    public class UserDTO
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
        public string EmailId { get; set; } = string.Empty;
        public long PhoneNumber { get; set; }
        public string DeliveryAddress { get; set; } = string.Empty;
        public string Role { get; set; } = "Customer";
    }
}
