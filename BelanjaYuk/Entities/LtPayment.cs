namespace BelanjaYuk.Entities;

public class LtPayment : BaseEntity
{
    public string IdPayment { get; set; } = string.Empty;

    public string PaymentName { get; set; } = string.Empty;

    // Navigation
    public ICollection<TrBuyerTransaction> Transactions { get; set; }
        = new List<TrBuyerTransaction>();
}