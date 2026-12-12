using System.ComponentModel.DataAnnotations;

namespace BelanjaYuk.DTOs.Cart;

public class UpdateCartDto
{
    [Range(1, 99)]
    public int Qty { get; set; }
}