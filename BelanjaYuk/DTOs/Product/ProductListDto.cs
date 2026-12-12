namespace BelanjaYuk.DTOs.Product;

public class ProductListDto
{
    public string IdProduct { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ProductDesc { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal DiscountProduct { get; set; }
    public int Qty { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? Image { get; set; }
}