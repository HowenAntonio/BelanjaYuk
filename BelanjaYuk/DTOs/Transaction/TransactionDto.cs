namespace BelanjaYuk.DTOs.Transaction;

public class TransactionDto
{
    public string IdBuyerTransaction { get; set; } = string.Empty;

    public string Payment { get; set; } = string.Empty;

    public decimal FinalPrice { get; set; }

    public List<TransactionDetailDto> Details { get; set; } = new();
}