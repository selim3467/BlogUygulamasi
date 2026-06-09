using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums; // CommentStatus enum için
using System.ComponentModel.DataAnnotations;

namespace BlogUygulama.Areas.Admin.Models.DTOs
{
    public record UserCommentCreateDTO
    {
        public string? Comment { get; init; }

        [Required(ErrorMessage = "Blog post seçmelisiniz!")]
        public int BlogPostId { get; init; }

        [Required(ErrorMessage = "Yorum durumu seçmelisiniz!")]
        public CommentStatus Status { get; init; } = CommentStatus.Pending;  // Öntanımlı durum
    }
}
