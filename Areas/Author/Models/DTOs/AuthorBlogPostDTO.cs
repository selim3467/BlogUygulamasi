using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace BlogUygulama.Areas.Author.Models.DTOs;

public record AuthorBlogPostDTO
{
    [Required(ErrorMessage = "Başlık zorunludur.")]
    public string Title { get; init; }

    public DateTime CreatedDate { get; init; }

    public string? UserEmail { get; init; }

    [Required(ErrorMessage = "İçerik zorunludur.")]
    public string Content { get; init; }

    [DataType(DataType.Upload)]
    public IFormFile? Image { get; set; }

    public string? ImageFileName { get; set; }

    [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
    public int CategoryId { get; init; } // ← dikkat: nullable

    public PostStatus Status { get; set; } = PostStatus.Draft;

    public bool Show { get; set; }

    public Category? Category { get; set; }
}
