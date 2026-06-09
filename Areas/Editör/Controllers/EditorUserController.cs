using BlogUygulama.Areas.Admin.Models.VMs;
using BlogUygulama.Areas.Editör.Models.DTOs;
using BlogUygulama.Contexts;
using BlogUygulama.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BlogUygulama.Areas.Editör.Controllers
{
    [Area("Editör")]
    public class EditorUserController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager;
        private readonly AppDbContext _context;

        public EditorUserController(UserManager<User> userManager, RoleManager<IdentityRole<int>> roleManager, AppDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var users = _userManager.Users.ToList();

            var userList = new List<EditorUserDTO>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userList.Add(new EditorUserDTO
                {
                    Id = user.Id,
                    Email = user.Email,
                    Name = user.Name,
                    UserName = user.UserName,
                    RoleInfo = roles.FirstOrDefault() ?? "Tanımsız"
                });
            }

            return View(userList);
        }

        // GET: Create
        [HttpGet]
        [Authorize(Roles = "Admin,Editör")]
        public IActionResult Create()
        {
            var roles = _roleManager.Roles.Select(r => r.Name).ToList();
            var model = new EditorUserEditDTO
            {
                Roles = roles
            };
            return View(model);
        }

        // POST: Create
        [HttpPost]
        [Authorize(Roles = "Admin,Editör")]
        public async Task<IActionResult> Create(EditorUserEditDTO model)
        {
            if (!ModelState.IsValid)
            {
                model.Roles = _roleManager.Roles.Select(r => r.Name).ToList();
                return View(model);
            }

            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null)
            {
                ModelState.AddModelError("", "Bu email zaten kullanılıyor.");
                model.Roles = _roleManager.Roles.Select(r => r.Name).ToList();
                return View(model);
            }

            var user = new User
            {
                UserName = model.UserName,
                Email = model.Email,
                Name = model.Name,
            };

            // Varsayılan şifre, istersen view'dan da alabilirsin.
            var defaultPassword = "Varsayilan123!";

            var result = await _userManager.CreateAsync(user, defaultPassword);
            if (!result.Succeeded)
            {
                ModelState.AddModelError("", string.Join(", ", result.Errors.Select(e => e.Description)));
                model.Roles = _roleManager.Roles.Select(r => r.Name).ToList();
                return View(model);
            }

            if (model.SelectedRoles != null && model.SelectedRoles.Any())
            {
                if (User.IsInRole("Admin"))
                {
                    // Admin istediği rolleri atayabilir.
                    var roleResult = await _userManager.AddToRolesAsync(user, model.SelectedRoles);
                    if (!roleResult.Succeeded)
                    {
                        await _userManager.DeleteAsync(user);
                        ModelState.AddModelError("", string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                        model.Roles = _roleManager.Roles.Select(r => r.Name).ToList();
                        return View(model);
                    }
                }
                else if (User.IsInRole("Editör"))
                {
                    // Editör sadece User rolü atayabilir.
                    var roleResult = await _userManager.AddToRoleAsync(user, "User");
                    if (!roleResult.Succeeded)
                    {
                        await _userManager.DeleteAsync(user);
                        ModelState.AddModelError("", string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                        model.Roles = _roleManager.Roles.Select(r => r.Name).ToList();
                        return View(model);
                    }
                }
            }
            else
            {
                // Rol seçilmemişse User rolü ver.
                await _userManager.AddToRoleAsync(user, "User");
            }

            TempData["Success"] = "Kullanıcı başarıyla oluşturuldu. Varsayılan şifre: " + defaultPassword;
            return RedirectToAction("Index");
        }

        // GET: Edit
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                TempData["Error"] = "Kullanıcı bulunamadı!";
                return RedirectToAction("Index");
            }

            var allRoles = _roleManager.Roles.Select(r => r.Name).ToList();
            var userRoles = await _userManager.GetRolesAsync(user);

            var model = new EditorUserEditDTO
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

        // POST: Edit
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(EditorUserEditDTO model)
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

            await _userManager.RemoveFromRolesAsync(user, existingRoles);
            await _userManager.AddToRolesAsync(user, model.SelectedRoles);

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["Success"] = "Kullanıcı başarıyla güncellendi!";
                return RedirectToAction("Index");
            }

            TempData["Error"] = "Güncelleme sırasında hata oluştu.";
            model.Roles = _roleManager.Roles.Select(r => r.Name).ToList();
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

            var model = new EditorUserEditDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                UserName = user.UserName,
                SelectedRoles = userRoles.ToList(),
                RoleInfo = userRoles.FirstOrDefault() ?? "Tanımsız Rol"
            };

            return View(model);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Editör")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                TempData["Error"] = "Kullanıcı bulunamadı!";
                return RedirectToAction("Index");
            }

            var model = new EditorUserDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                UserName = user.UserName
            };

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin,Editör")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                TempData["Error"] = "Kullanıcı bulunamadı!";
                return RedirectToAction("Index");
            }

            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Contains("Admin") && !User.IsInRole("Admin"))
            {
                TempData["Error"] = "Admin kullanıcıları silmeye yetkiniz yok!";
                return RedirectToAction("Index");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Yorumları sil
                var userComments = await _context.UserComments
                    .Where(uc => uc.UserId == user.Id)
                    .ToListAsync();

                if (userComments.Any())
                    _context.UserComments.RemoveRange(userComments);

                // 2. Gönderim kayıtlarını sil
                var postSends = await _context.PostSends
                    .Where(ps => ps.UserId == user.Id)
                    .ToListAsync();

                if (postSends.Any())
                    _context.PostSends.RemoveRange(postSends);

                // 3. Blog gönderilerini sil
                var blogPosts = await _context.BlogPosts
                    .Where(bp => bp.UserId == user.Id)
                    .ToListAsync();

                if (blogPosts.Any())
                    _context.BlogPosts.RemoveRange(blogPosts);

                // Değişiklikleri kaydet
                await _context.SaveChangesAsync();

                // 4. Kullanıcıyı sil
                var result = await _userManager.DeleteAsync(user);
                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();
                    TempData["Error"] = "Kullanıcı silinemedi!";
                    return RedirectToAction("Index");
                }

                await transaction.CommitAsync();
                TempData["Success"] = "Kullanıcı ve ilişkili veriler başarıyla silindi!";
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                TempData["Error"] = $"Hata oluştu: {ex.InnerException?.Message ?? ex.Message}";
            }

            return RedirectToAction("Index");
        }
    }
}
