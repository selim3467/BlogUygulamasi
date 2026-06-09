namespace BlogUygulama.Areas.Editör.Models.DTOs;
    using BlogUygulama.Models.Enums;


    public record EditorBlogPostDTO
    {
        public string Title { get; init; }
        public string Content { get; init; }
        public string? Image { get; init; }
        public int CategoryId { get; init; }
        public PostStatus Status { get; set; } = PostStatus.Draft; // default taslak olarak
        public bool Show { get; set; }  // Bu, görünürlük için kalabilir veya kaldırabilirsin



    }


