namespace BlogUygulama.Areas.Admin.Models.DTOs
{
    public record UserCommentDTO
    {
        public int Id { get; init; }
        public string? Comment { get; init; }
        public int BlogPostId { get; init; }  // Yorumun hangi gönderiye ait olduğu
        public bool CommentStatus { get; init; }     // Yorumun durumu (aktif/pasif)

    }
}
