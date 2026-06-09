using Microsoft.AspNetCore.Identity;

namespace BlogUygulama.Models.Entities
{
    public class User : IdentityUser<int>,IBase
    {
        public User()
        {
        }

        // İstersen parametreli constructor kaldırabilirsin veya sade tutabilirsin
        // Identity zaten Password'u hash olarak tutar.
        
        public string Name { get; set; } = string.Empty;
        public string? SureName { get; set; }
        public string Image { get; set; } = "default.png";
        public bool Status { get; set; }

        public ICollection<UserFollow> Followers { get; set; } // Beni takip edenler
        public ICollection<UserFollow> Followings { get; set; } // Benim takip ettiklerim


        // Bir kullanıcı birden fazla blog post yazabilir
        public virtual ICollection<BlogPost> BlogPosts { get; set; } = new List<BlogPost>();

        // Bir kullanıcı birden fazla yorum yapabilir
        public virtual ICollection<UserComment> UserComments { get; set; } = new List<UserComment>();
        public virtual ICollection<BlogPostLike> Likes { get; set; } = new List<BlogPostLike>();

        public virtual ICollection<PostSend> PostSends { get; set; } = new List<PostSend>();
    }



}
