using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace BlogUygulama.Areas.Editör.Models.DTOs
{
    public record EditorUserCommentCreateDTO
    {
        public string? Comment { get; init; }

        [Required(ErrorMessage = "Blog post seçmelisiniz!")]
        public int BlogPostId { get; init; }

        public CommentStatus Status { get; init; } = CommentStatus.Pending; // bool yerine enum kullanıldı ve default değeri ayarlandı
    }
}
