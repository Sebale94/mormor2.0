

using Api.DTOs.Orders;

namespace Api.DTOs.Customers
{
    public class CustomerDto:BaseCustomerDto
    {
        public string Id { get; set; } = string.Empty;

        public List<OrderDto> Orders { get; set; } = [];
    }
}