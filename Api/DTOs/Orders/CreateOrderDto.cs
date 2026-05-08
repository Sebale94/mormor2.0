

namespace Api.DTOs.Orders
{
    public class CreateOrderDto
    {
        public string CustomerId { get; set; } = string.Empty;

        public List<CreateOrderItemDto> OrderItems { get; set; } = [];
    }
}