using System.ComponentModel.DataAnnotations;

namespace BelanjaYuk.DTOs.Product;

public class CreateProductDto
{
    [Required]
    [MaxLength(200)]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string ProductDesc { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    [Range(0, double.MaxValue)]
    public decimal DiscountProduct { get; set; }

    [Range(0, int.MaxValue)]
    public int Qty { get; set; }

    [Required]
    public string IdCategory { get; set; } = string.Empty;

    [Required]
    public string IdUserSeller { get; set; } = string.Empty;

    public List<string> Images { get; set; } = new();
}