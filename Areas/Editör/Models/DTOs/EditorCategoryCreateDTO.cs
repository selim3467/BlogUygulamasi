using System.ComponentModel.DataAnnotations;

namespace BlogUygulama.Areas.Editör.Models.DTOs
{
    public record EditorCategoryCreateDTO
    {
        [Required(ErrorMessage = "Kategori adi boş geçilemez!")]
        public string Name { get; init; }
    }
}
