namespace BelanjaYuk.Entities;

public class TrProductImages : BaseEntity
{
    public string IdProductImages { get; set; } = string.Empty;

    public string IdProduct { get; set; } = string.Empty;

    public string ProductImage { get; set; } = string.Empty;

    // Navigation
    public MsProduct Product { get; set; } = null!;
}