using BlogUygulama.Areas.Editör.Models.DTOs; //burada EditorUserDTO'yu kullanabilmek için gerekli(Adöin.Models.DTo sildik) namespace'i ekledik.
using BlogUygulama.Models.Entities;
using BlogUygulama.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;


namespace BlogUygulama.Areas.Editör.Controllers
{
    [Area("Editör")]
    public class EditorController : Controller //burada CategoryController yerine EditorController yazdık çünkü hata veriyordu.
    {
        private readonly UserManager<User> _userManager;


        public EditorController(UserManager<User> userManager)
        {
            _userManager = userManager;

        }

        public async Task<IActionResult> Index()
        {
            var adminUsers = await _userManager.GetUsersInRoleAsync("Editör");

            var userDtos = adminUsers.Select(user => new EditorUserDTO
            {
                Id = user.Id,
                UserName = user.UserName,
                Name = user.Name,    // Eğer Name özelliği User sınıfınızda varsa
                Email = user.Email
            }).ToList();

            return View(userDtos);
        }





    }
}
