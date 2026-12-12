namespace BelanjaYuk.Entities;

public class LtCategory : BaseEntity
{
    public string IdCategory { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    // Navigation
    public ICollection<MsProduct> Products { get; set; }
        = new List<MsProduct>();
}