namespace BelanjaYuk.Entities;

public class TrBuyerTransaction : BaseEntity
{
    public string IdBuyerTransaction { get; set; } = string.Empty;

    public string IdUser { get; set; } = string.Empty;

    public string IdPayment { get; set; } = string.Empty;

    public decimal FinalPrice { get; set; }

    public int? Rating { get; set; }

    public string? RatingComment { get; set; }


    // Navigation

    public MsUser User { get; set; } = null!;

    public LtPayment Payment { get; set; } = null!;

    public ICollection<TrBuyerTransactionDetail> Details { get; set; }
        = new List<TrBuyerTransactionDetail>();
}