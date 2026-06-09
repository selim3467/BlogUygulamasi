using BlogUygulama.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace BlogUygulama.Areas.Editör.Models.DTOs
{
    public record EditorUserCommentEditDTO
    {
        [Required]
        public int Id { get; set; }
        public string? Comment { get; set; }

        [Required(ErrorMessage = "Bir blog yazısı seçmelisiniz!")]
        public int BlogPostId { get; set; }

        public CommentStatus Status { get; set; }  // bool yerine enum kullanıldı
    }
}
