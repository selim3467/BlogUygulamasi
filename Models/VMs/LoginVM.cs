using System.ComponentModel.DataAnnotations;

namespace BlogUygulama.Models.VMs
{
    public class LoginVM
    {        
       
        [Required(ErrorMessage = "Email Alanı Boş Geçilemez!")]
        [EmailAddress(ErrorMessage = "Email adresi formatına uygun bir giriş yapınız!")]
        [Display(Name = "E-Mail: ")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre Alanı Boş Geçilemez!")]
        [Display(Name = "Şifre: ")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
  
        [Display(Name = "Beni Hatırla: ")]       
        public bool RememberMe { get; set; }
    }
}
