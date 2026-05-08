namespace Api.DTOs.Products;

public class BaseProductDto
{
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Weight { get; set; }
    public int PackageSize { get; set; }
    public DateTime ExpireDate { get; set; } = DateTime.Now;
    public DateTime Produced { get; set; } = DateTime.Now;
}
