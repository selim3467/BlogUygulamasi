using System.ComponentModel.DataAnnotations;

namespace BlogUygulama.Areas.Admin.Models.VMs
{
    public class UserCreateVM
    {

        [Required(ErrorMessage = "UserName boş geçilemez!")]
        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Name boş geçilemez!")]
        [Display(Name = "İsim")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email boş geçilemez!")]
        [Display(Name = "Email")]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public List<string> Roles { get; set; }
    }
}
