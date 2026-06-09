using System.ComponentModel.DataAnnotations;

namespace BlogUygulama.Areas.Admin.Models.DTOs
{
    public record UserDTO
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

        public bool Status { get; set; }



    }
}
