namespace Core.Entites;

public class OrderItems:BaseEntity
{
    public string OrderId { get; set; } = string.Empty;
    public Order Order { get; set; } = null!;

    public string ProductId { get; set; } = string.Empty;
    public Product Product { get; set; } = null!;

    public int Amount { get; set; }
    public decimal Price { get; set; }
    public decimal TotalPrice { get; set; }
}
