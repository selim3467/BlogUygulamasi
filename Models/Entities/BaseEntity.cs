using BlogUygulama.Models.Enums;

namespace BlogUygulama.Models.Entities
{
    public abstract class BaseEntity : IBase
    {
        public int Id { get; set; }
        public DateTime CreateDate { get; set; } = DateTime.Now;
        public DateTime? DeleteDate { get; set; } = null;

        // Status enum olarak, default Active
        public Status EntityStatus { get; set; } = Status.Active;

    }
}
