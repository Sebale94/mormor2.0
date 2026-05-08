using Api.DTOs.Products;

namespace Api.DTOs.Orders

{
    public class OrderItemDto
    {
        public string Id { get; set; } = string.Empty;

        public int Amount { get; set; }

        public decimal Price { get; set; }

        public decimal TotalPrice { get; set; }

        public ProductDto Product { get; set; } = null!;
    }
}