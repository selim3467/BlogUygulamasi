namespace BlogUygulama.Models.Entities
{
    public class Author:BaseEntity
    {
        public Author()
        {
        }

        // İstersen parametreli constructor kaldırabilirsin veya sade tutabilirsin
        // Identity zaten Password'u hash olarak tutar.

        public string UserName { get; set; }
        public string Name { get; set; }   
        public string Image { get; set; } = "default.png";


        // Bir kullanıcı birden fazla blog post yazabilir
        public virtual ICollection<BlogPost> BlogPosts { get; set; } = new List<BlogPost>();

        // Bir kullanıcı birden fazla yorum yapabilir
        public virtual ICollection<UserComment> UserComments { get; set; } = new List<UserComment>();

        public virtual ICollection<PostSend> PostSends { get; set; } = new List<PostSend>();
    }
}
