namespace BelanjaYuk.DTOs.Cart;

public class CartResponseDto
{
    public List<CartItemDto> Items { get; set; } = new();

    public decimal Subtotal { get; set; }

    public decimal TotalDiscount { get; set; }

    public decimal ShippingCost { get; set; }

    public decimal Total { get; set; }
}