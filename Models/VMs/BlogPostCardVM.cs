using BlogUygulama.Models.Entities;

namespace BlogUygulama.Models.VMs
{
    public class BlogPostCardVM
    {
        public List<BlogPost> BlogPosts { get; set; }=new List<BlogPost>();
        public List<User> Users { get; set; } = new List<User>();
    }
}
