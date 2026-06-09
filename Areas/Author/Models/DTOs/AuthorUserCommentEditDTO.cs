using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace BlogUygulama.Areas.Author.Models.DTOs
{
    public record AuthorUserCommentEditDTO
    {
        [Required]
        public int Id { get; init; }  // record içinde set yerine init kullanılır
        public string? Comment { get; init; }

        [Required(ErrorMessage = "Bir blog yazısı seçmelisiniz!")]
        public int BlogPostId { get; init; }

        public CommentStatus Status { get; init; }  // bool yerine enum kullanıldı
    }
}
