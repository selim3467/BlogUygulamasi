using BlogUygulama.Areas.Admin.Models.DTOs;
using BlogUygulama.Models.Entities;
using BlogUygulama.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol;

namespace BlogUygulama.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<User> _userManager;
          

        public AdminController(UserManager<User> userManager)
        {
            _userManager = userManager;
            
        }

        public async Task<IActionResult> Index()
        {
            var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");

            var userDtos = adminUsers.Select(user => new UserDTO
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
