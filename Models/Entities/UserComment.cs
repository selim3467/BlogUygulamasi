using BlogUygulama.Models.Enums;

namespace BlogUygulama.Models.Entities
{
    public class UserComment : BaseEntity
    {
        // Parametresiz yapıcı (EF için önerilir)
        public UserComment()
        {
        }

        public UserComment(string? comment)
        {
            Comment = comment;
        }

        public string? Comment { get; set; }

        // Yorumun ait olduğu blog post
        public int BlogPostId { get; set; }
        public virtual BlogPost BlogPost { get; set; }

        // Yorum yapan kullanıcı
        public int UserId { get; set; }
        public virtual User User { get; set; }

        // Yorumun durumu (varsayılan: Beklemede)
        public CommentStatus Status { get; set; } = CommentStatus.Pending;
    }
}
