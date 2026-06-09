using BlogUygulama.Models.Enums;

namespace BlogUygulama.Areas.Admin.Models.DTOs
{
    public record UserCommentDetailsDTO
    {
        public int Id { get; init; }
        public string? Comment { get; init; }
        public int BlogPostId { get; init; }
        public CommentStatus Status { get; init; }

        // Eklenen alanlar:
        public string? BlogPostTitle { get; init; }
        public string? UserName { get; init; }
    }
}
