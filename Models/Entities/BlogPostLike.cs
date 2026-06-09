namespace BlogUygulama.Models.Entities
{
    public class BlogPostLike : BaseEntity
    {
        public int BlogPostId { get; set; }
        public virtual BlogPost BlogPost { get; set; }

        public int UserId { get; set; }
        public virtual User User { get; set; }
    }
}
