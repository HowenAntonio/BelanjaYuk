namespace BelanjaYuk.Entities;

public class MsProduct : BaseEntity
{
    public string IdProduct { get; set; } = string.Empty;

    public string IdUserSeller { get; set; } = string.Empty;

    public string IdCategory { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public string ProductDesc { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public decimal DiscountProduct { get; set; }

    public int Qty { get; set; }


    // Navigation

    public MsUserSeller Seller { get; set; } = null!;

    public LtCategory Category { get; set; } = null!;

    public ICollection<TrProductImages> Images { get; set; }
        = new List<TrProductImages>();

    public ICollection<TrBuyerCart> BuyerCarts { get; set; }
        = new List<TrBuyerCart>();

    public ICollection<TrBuyerTransactionDetail> TransactionDetails
        = new List<TrBuyerTransactionDetail>();
}