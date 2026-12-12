namespace BelanjaYuk.Entities;

public class TrHomeAddress : BaseEntity
{
    public string IdHomeAddress { get; set; } = string.Empty;

    public string IdUser { get; set; } = string.Empty;

    public string Provinsi { get; set; } = string.Empty;

    public string KotaKabupaten { get; set; } = string.Empty;

    public string Kecamatan { get; set; } = string.Empty;

    public string KodePos { get; set; } = string.Empty;

    public string HomeAddressDesc { get; set; } = string.Empty;

    public bool IsPrimaryAddress { get; set; }

    // Navigation
    public MsUser User { get; set; } = null!;
}