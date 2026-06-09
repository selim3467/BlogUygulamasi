using System.ComponentModel.DataAnnotations;

namespace BlogUygulama.Areas.Editör.Models.DTOs
{
    public record EditorUserDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "UserName boş geçilemez!")]
        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Name boş geçilemez!")]
        [Display(Name = "İsim")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email boş geçilemez!")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        public string? RoleInfo { get; set; } // Eklenen satır
    }
}
