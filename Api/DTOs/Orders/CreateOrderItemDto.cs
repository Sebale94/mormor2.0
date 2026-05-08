namespace Api.DTOs.Orders


{
    public class CreateOrderItemDto
    {
        public string ProductId { get; set; } = string.Empty;

        public int Amount { get; set; }
    }
}