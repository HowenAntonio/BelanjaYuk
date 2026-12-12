namespace BelanjaYuk.DTOs.Cart;

public class CartItemDto
{
    public string IdBuyerCart { get; set; } = string.Empty;

    public string IdProduct { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public string? Image { get; set; }

    public decimal Price { get; set; }

    public decimal DiscountProduct { get; set; }

    public decimal PriceAfterDiscount { get; set; }

    public int Qty { get; set; }

    public decimal Subtotal { get; set; }
}