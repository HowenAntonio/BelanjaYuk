namespace BelanjaYuk.Entities;

public class MsUserPassword : BaseEntity
{
    public string IdUserPassword { get; set; } = string.Empty;

    public string IdUser { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    // Navigation
    public MsUser User { get; set; } = null!;
}