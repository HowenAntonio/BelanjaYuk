using System.ComponentModel.DataAnnotations;

namespace BelanjaYuk.DTOs.Transaction;

public class CheckoutDto
{
    [Required]
    public string IdPayment { get; set; } = string.Empty;
}