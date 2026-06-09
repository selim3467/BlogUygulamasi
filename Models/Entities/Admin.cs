using Microsoft.AspNetCore.Identity;

namespace BlogUygulama.Models.Entities
{
    public class Admin : BaseEntity
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
