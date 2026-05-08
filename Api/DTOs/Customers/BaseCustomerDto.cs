

namespace Api.DTOs.Customers
{
    public class BaseCustomerDto
    {
        public string ContactPerson { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string StoreName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string BillingAddress { get; set; } = string.Empty;

    }
}