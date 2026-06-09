using BlogUygulama.Models.Enums;
using Microsoft.Build.Framework;
using System.ComponentModel.DataAnnotations;

namespace BlogUygulama.Areas.Admin.Models.DTOs
{
    public record BlogPostDTO
    {
        public int Id { get; init; }

        public string Title { get; init; }
        public string Content { get; init; }       
        public string? Image { get; set; }
        public int CategoryId { get; init; }        
        public bool Show { get; init; } = false;          // Eklendi
        public PostStatus Status { get; init; } = PostStatus.Draft;  // Eklendi
    }
}
