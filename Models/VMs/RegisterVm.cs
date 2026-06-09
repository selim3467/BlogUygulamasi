using System.ComponentModel.DataAnnotations;

namespace BlogUygulama.Models.VMs
{
    public class RegisterVm
    {
        [Required(ErrorMessage = "Email Alanı Boş Geçilemez!")]
        [Display(Name = "İsim")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email Alanı Boş Geçilemez!")]
        [EmailAddress(ErrorMessage = "Email adresi formatına uygun bir giriş yapınız!")]
        [Display(Name = "E-Mail")]
        public string Email { get; set; }

        public IFormFile? ProfileImage { get; set; }

        [Required(ErrorMessage = "Şifre alanı boş geçilemez!")]
        [Display(Name = "Şifre: ")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Şifre Tekrar: ")]
        [Compare("Password", ErrorMessage = "Girilen şifreler aynı değil!")] //Karşılaştırma şifre tekrarı
        public string ConfirmPassword { get; set; }
    }
}
