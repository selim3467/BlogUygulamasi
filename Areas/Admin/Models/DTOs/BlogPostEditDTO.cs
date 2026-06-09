using BlogUygulama.Models.Enums;

namespace BlogUygulama.Areas.Admin.Models.DTOs
{
    public record BlogPostEditDTO
    {
        public int Id { get; init; }                       // Edit için önemli
        public string Title { get; init; }
        public string Content { get; init; }
        public string? Image { get; init; }
        public bool Show { get; set; } = false;
        public int CategoryId { get; init; }
        public PostStatus Status { get; set; } = PostStatus.Draft;
    }
}
