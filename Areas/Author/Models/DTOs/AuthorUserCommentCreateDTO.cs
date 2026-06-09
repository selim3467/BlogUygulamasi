using BlogUygulama.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace BlogUygulama.Areas.Author.Models.DTOs
{
    public record AuthorUserCommentCreateDTO
    {
        public string? Comment { get; init; }

        [Required(ErrorMessage = "Blog post seçmelisiniz!")]
        public int BlogPostId { get; init; }

        public CommentStatus Status { get; init; } = CommentStatus.Pending; // PostStatus değil, CommentStatus kullanıldı
    }
}
