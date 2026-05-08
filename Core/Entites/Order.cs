namespace Core.Entites;

public class Order:BaseEntity
{
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public string OrderNumber { get; set; } = string.Empty;
    public Customer Customer { get; set; } = null!;
    public string CustomerId { get; set; } = string.Empty;
    public List<OrderItems> OrderItems { get; set; } = [];

    
}
