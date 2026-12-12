namespace BelanjaYuk.Entities;

public class TrBuyerTransactionDetail : BaseEntity
{
    public string IdBuyerTransactionDetail { get; set; } = string.Empty;

    public string IdBuyerTransaction { get; set; } = string.Empty;

    public string IdProduct { get; set; } = string.Empty;

    public int Qty { get; set; }

    public decimal PriceProduct { get; set; }

    public decimal DiscountProduct { get; set; }

    public int? Rating { get; set; }

    public string? RatingComment { get; set; }


    // Navigation

    public TrBuyerTransaction Transaction { get; set; } = null!;

    public MsProduct Product { get; set; } = null!;
}