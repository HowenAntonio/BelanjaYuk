namespace BelanjaYuk.DTOs.Product;

public class ProductDetailDto
{
    public string IdProduct { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ProductDesc { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal DiscountProduct { get; set; }
    public int Qty { get; set; }
    public string Category { get; set; } = string.Empty;
    public List<string> Images { get; set; } = new();
}