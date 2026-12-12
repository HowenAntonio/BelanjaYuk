namespace BelanjaYuk.Entities;

public abstract class BaseEntity
{
    public DateTime DateIn { get; set; }

    public string UserIn { get; set; } = string.Empty;

    public DateTime? DateUp { get; set; }

    public string? UserUp { get; set; }

    public bool IsActive { get; set; }
}