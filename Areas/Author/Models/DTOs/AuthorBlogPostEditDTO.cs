using BlogUygulama.Models.Enums;

namespace BlogUygulama.Areas.Author.Models.DTOs
{
    public record AuthorBlogPostEditDTO
    {
        public string Title { get; init; }
        public string Content { get; init; }
        public IFormFile? Image { get; init; }
        public bool Show { get; init; }
        public int CategoryId { get; init; }
        public PostStatus Status { get; init; } = PostStatus.Draft; // Enum eklendi, varsayılan taslak
    }
}
