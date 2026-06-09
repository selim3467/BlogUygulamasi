using BlogUygulama.Models.Entities;

namespace BlogUygulama.Areas.Editör.Models.DTOs
{
    public class AuthorDraftsVM
    {
        public List<BlogPost> Drafts { get; set; } = new List<BlogPost>();
        public string Message { get; set; } = "";
        public int DraftCount => Drafts?.Count ?? 0;
    }
}
