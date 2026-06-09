using BlogUygulama.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace BlogUygulama.Areas.Admin.Models.DTOs
{
    public record UserCommentEditDTO
    {
        [Required]
        public int Id { get; set; }

        public string? Comment { get; set; }

        [Required(ErrorMessage = "Bir blog yazısı seçmelisiniz!")]
        public int BlogPostId { get; set; }

        [Required(ErrorMessage = "Yorum durumu seçmelisiniz!")]
        public CommentStatus Status { get; set; } = CommentStatus.Pending;
        public string? BlogPostTitle { get; set; }
        public string? UserName { get; set; }

    }
}
