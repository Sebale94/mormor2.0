

using Api.DTOs.Customers;

namespace Api.DTOs.Orders
{
    public class OrderDto
    {
        public string Id { get; set; } = string.Empty;

        public string OrderNumber { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; }

        public CustomerForOrderDto Customer { get; set; } = null!;

        public List<OrderItemDto> OrderItems { get; set; } = [];
    }
}