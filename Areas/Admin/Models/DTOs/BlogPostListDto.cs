using BlogUygulama.Models.Enums;

namespace BlogUygulama.Areas.Admin.Models.DTOs
{
    public record BlogPostListDto
    {
        public int Id { get; set; }
        public string Title { get; init; }
        public string Content { get; init; }
        public string? Image { get; init; }
        public DateTime CreateDate { get; init; }
        public DateTime? DeleteDate { get; init; }
        public PostStatus Status { get; init; }
        public string CategoryName { get; init; }  // BU SATIR ÖNEMLİ
        public string UserName { get; init; }
    }
}
