namespace BlogUygulama.Areas.Author.Models.DTOs
{
    public record AuthorUserCommentDTO
    {
        public int Id { get; init; }
        public string Comment { get; init; }  // Content yerine Comment olarak düzeltildi
        public string UserName { get; init; }
        public DateTime CreateDate { get; init; }  // CreatedDate yerine CreateDate olarak düzeltildi
        public string? BlogPostTitle { get; set; }
    }
}
