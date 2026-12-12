namespace BelanjaYuk.Entities;

public class MsUserSeller : BaseEntity
{
    public string IdUserSeller { get; set; } = string.Empty;

    public string IdUser { get; set; } = string.Empty;

    public string SellerName { get; set; } = string.Empty;

    public string SellerDesc { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string SellerCode { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    // Navigation
    public MsUser User { get; set; } = null!;

    public ICollection<MsProduct> Products { get; set; }
        = new List<MsProduct>();
}