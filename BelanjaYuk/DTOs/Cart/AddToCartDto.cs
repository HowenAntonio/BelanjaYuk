using System.ComponentModel.DataAnnotations;

namespace BelanjaYuk.DTOs.Cart;

public class AddToCartDto
{
    [Required]
    public string IdProduct { get; set; } = string.Empty;

    [Range(1, 99)]
    public int Qty { get; set; }
}