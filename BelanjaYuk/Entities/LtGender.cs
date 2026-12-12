using BelanjaYuk.Entities;

namespace BelanjaYuk.Entities
{
    public class LtGender : BaseEntity
    {
        public string IdGender { get; set; } = string.Empty;

        public string GenderName { get; set; } = string.Empty;

        // Navigation
        public ICollection<MsUser> Users { get; set; }
            = new List<MsUser>();
    }
}
