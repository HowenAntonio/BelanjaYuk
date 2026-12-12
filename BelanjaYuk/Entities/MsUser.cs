using BelanjaYuk.Entities;

namespace BelanjaYuk.Entities;

public class MsUser : BaseEntity
{
    public string IdUser { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public DateTime? DOB { get; set; }

    public string IdGender { get; set; } = string.Empty;


    // Navigation

    public LtGender Gender { get; set; } = null!;

    public MsUserPassword? Password { get; set; }

    public ICollection<TrHomeAddress> HomeAddresses { get; set; }
        = new List<TrHomeAddress>();

    public ICollection<MsUserSeller> Sellers { get; set; }
        = new List<MsUserSeller>();

    public ICollection<TrBuyerCart> BuyerCarts { get; set; }
        = new List<TrBuyerCart>();

    public ICollection<TrBuyerTransaction> Transactions { get; set; }
        = new List<TrBuyerTransaction>();
}