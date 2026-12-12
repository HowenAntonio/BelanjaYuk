namespace BelanjaYuk.DTOs.Transaction;

public class TransactionDetailDto
{
    public string IdProduct { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public int Qty { get; set; }

    public decimal PriceProduct { get; set; }

    public decimal DiscountProduct { get; set; }

    public decimal Subtotal { get; set; }
}