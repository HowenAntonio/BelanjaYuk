namespace BelanjaYuk.Entities;

public class TrBuyerCart : BaseEntity
{
    public string IdBuyerCart { get; set; } = string.Empty;

    public string IdProduct { get; set; } = string.Empty;

    public string IdUser { get; set; } = string.Empty;

    public int Qty { get; set; }


    // Navigation

    public MsProduct Product { get; set; } = null!;

    public MsUser User { get; set; } = null!;
}