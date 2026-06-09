using BlogUygulama.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace BlogUygulama.Models.Entities
{
    public class BlogPost : BaseEntity
    {
        public BlogPost()
        {
        }

        public string Title { get; set; }
        public string Content { get; set; }
        
        public string? Image { get; set; }
        public bool Show { get; set; } = false;

        // Bir blog postun bir kategorisi vardır
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }

        // Bir blog post bir kullanıcıya aittir
        public int UserId { get; set; }
        public virtual User User { get; set; }

        // Bir blog postun birden fazla yorumu olabilir
        public virtual ICollection<UserComment> UserComments { get; set; } = new List<UserComment>();
        public virtual ICollection<BlogPostLike> Likes { get; set; } = new List<BlogPostLike>();

        public virtual ICollection<PostSend> PostSends { get; set; } = new List<PostSend>();

        public PostStatus Status { get; set; } = PostStatus.Draft;
    }
}
