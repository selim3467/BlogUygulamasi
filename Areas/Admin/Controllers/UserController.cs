using BlogUygulama.Areas.Admin.Models.DTOs;
using BlogUygulama.Areas.Admin.Models.VMs;
using BlogUygulama.Contexts; // DbContext için
using BlogUygulama.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Linq;

namespace BlogUygulama.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager;
        private readonly AppDbContext _context;

        public UserController(UserManager<User> userManager, RoleManager<IdentityRole<int>> roleManager, AppDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public IActionResult Index()
        {
            var users = _userManager.Users.ToList().Select(x => new UserDTO
            {
                Id = x.Id,
                Email = x.Email,
                Name = x.Name,
                UserName = x.UserName,
                Status = x.Status,
            });
            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                TempData["Error"] = "Kullanıcı bulunamadı!";
                return RedirectToAction("Index");
            }

            var allRoles = _roleManager.Roles.Select(x => x.Name).ToList();
            var userRoles = await _userManager.GetRolesAsync(user);

            var model = new UserEditDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                UserName = user.UserName,
                Roles = allRoles,
                SelectedRoles = userRoles.ToList()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(UserEditDTO model)
        {
            var user = await _userManager.FindByIdAsync(model.Id.ToString());
            if (user == null)
            {
                TempData["Error"] = "Kullanıcı bulunamadı!";
                return RedirectToAction("Index");
            }

            user.Name = model.Name;
            user.Email = model.Email;
            user.UserName = model.UserName;

            var existingRoles = await _userManager.GetRolesAsync(user);

            // Roller güncelleme
            await _userManager.RemoveFromRolesAsync(user, existingRoles);
            await _userManager.AddToRolesAsync(user, model.SelectedRoles);

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["Success"] = "Kullanıcı başarıyla güncellendi!";
                return RedirectToAction("Index");
            }

            TempData["Error"] = "Güncelleme sırasında hata oluştu.";
            model.Roles = _roleManager.Roles.Select(x => x.Name).ToList(); // Roller tekrar yüklenmeli
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                TempData["Error"] = "Kullanıcı bulunamadı!";
                return RedirectToAction("Index");
            }

            var userRoles = await _userManager.GetRolesAsync(user);

            var model = new UserEditDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                UserName = user.UserName,
                SelectedRoles = userRoles.ToList()
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                TempData["Error"] = "Kullanıcı bulunamadı!";
                return RedirectToAction("Index");
            }

            var model = new UserDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                UserName = user.UserName
            };

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                TempData["Error"] = "Kullanıcı bulunamadı!";
                return RedirectToAction("Index");
            }

            var userId = user.Id;

            // İlişkili verileri temizle

            // Kullanıcıya ait blog gönderileri
            var blogPosts = _context.BlogPosts.Where(bp => bp.UserId == userId).ToList();

            // Blog gönderilerine ait beğeniler, yorumlar, post gönderimleri
            foreach (var post in blogPosts)
            {
                _context.BlogPostLikes.RemoveRange(_context.BlogPostLikes.Where(l => l.BlogPostId == post.Id));
                _context.UserComments.RemoveRange(_context.UserComments.Where(c => c.BlogPostId == post.Id));
                _context.PostSends.RemoveRange(_context.PostSends.Where(ps => ps.BlogPostId == post.Id));
            }

            // Blog gönderilerini sil
            _context.BlogPosts.RemoveRange(blogPosts);

            // Kullanıcıya ait diğer ilişkili veriler
            _context.BlogPostLikes.RemoveRange(_context.BlogPostLikes.Where(l => l.UserId == userId));
            _context.UserComments.RemoveRange(_context.UserComments.Where(c => c.UserId == userId));
            _context.UserFollows.RemoveRange(_context.UserFollows.Where(f => f.FollowerId == userId || f.FollowingId == userId));
            _context.PostSends.RemoveRange(_context.PostSends.Where(ps => ps.UserId == userId));

            await _context.SaveChangesAsync();

            // Sonra kullanıcıyı sil
            var result = await _userManager.DeleteAsync(user);

            if (result.Succeeded)
            {
                TempData["Success"] = "Kullanıcı başarıyla silindi!";
            }
            else
            {
                TempData["Error"] = "Kullanıcı silinemedi!";
            }

            return RedirectToAction("Index");
        }
    }
}
