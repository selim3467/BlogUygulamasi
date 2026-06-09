using System.ComponentModel.DataAnnotations;

namespace BlogUygulama.Areas.Admin.Models.DTOs
{
    public record CategoryCreateDTO
    {
        [Required(ErrorMessage = "Kategori adi boş geçilemez!")]
        public string Name { get; init; }
    }
}
