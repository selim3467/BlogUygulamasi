using BlogUygulama.Areas.Admin.Models.DTOs;
using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums;  // enumlar burada
using BlogUygulama.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using BlogUygulama.Areas.Editör.Models.DTOs;
using System.Linq;

namespace BlogUygulama.Areas.Editör.Controllers
{
    [Area("Editör")]
    public class EditorBlogPostController : Controller
    {
        private readonly IBlogPostService _EditorblogPostService;
        private readonly UserManager<User> _EditoruserManager;

        public EditorBlogPostController(IBlogPostService blogPostService, UserManager<User> userManager)
        {
            _EditorblogPostService = blogPostService;
            _EditoruserManager = userManager;
        }

        private bool IsAdminOrEditor()
        {
            return User.IsInRole("Admin") || User.IsInRole("Editör");
        }

        public IActionResult Index()
        {
            try
            {
                // Yalnızca yayımlanmış gönderiler
                var posts = _EditorblogPostService.GetAll()
                    .Where(bp => bp.Status == PostStatus.Published)
                    .ToList();

                return View(posts);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Gönderiler yüklenemedi!: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Editör")]
        public IActionResult Create()
        {
            LoadCategories();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(EditorBlogPostDTO model)
        {
            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View(model);
            }

            try
            {
                var user = await _EditoruserManager.GetUserAsync(User);
                if (user == null)
                {
                    TempData["Error"] = "Kullanıcı bilgisi alınamadı.";
                    return RedirectToAction("Index");
                }

                var blogPost = new BlogPost
                {
                    Title = model.Title,
                    Content = model.Content,
                    Image = string.IsNullOrEmpty(model.Image) ? "default.jpg" : model.Image,
                    CategoryId = model.CategoryId,
                    UserId = user.Id,
                    Status = PostStatus.Draft, // Yeni gönderi taslak olarak
                    Show = false,
                    CreateDate = DateTime.Now
                };

                _EditorblogPostService.Add(blogPost);

                TempData["Success"] = $"{model.Title} adlı içerik başarıyla eklendi!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Hata oluştu: {ex.Message}";
                LoadCategories();
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            try
            {
                var post = _EditorblogPostService.GetById(id);

                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (post == null || string.IsNullOrEmpty(userIdString) || post.UserId != int.Parse(userIdString))
                {
                    TempData["Error"] = "Bu gönderiyi düzenlemeye yetkiniz yok!";
                    return RedirectToAction("Index");
                }

                var model = new EditorBlogPostEditDTO
                {
                    Title = post.Title,
                    Content = post.Content,
                    Image = post.Image,
                    CategoryId = post.CategoryId
                };

                LoadCategories(post.CategoryId);

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Gönderi bulunamadı! {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public IActionResult Edit(int id, EditorBlogPostEditDTO model)
        {
            if (!ModelState.IsValid)
            {
                LoadCategories(model.CategoryId);
                return View(model);
            }

            try
            {
                var post = _EditorblogPostService.GetById(id);

                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (post == null || string.IsNullOrEmpty(userIdString) || post.UserId != int.Parse(userIdString))
                {
                    TempData["Error"] = "Bu gönderiyi düzenlemeye yetkiniz yok!";
                    return RedirectToAction("Index");
                }

                post.Title = model.Title;
                post.Content = model.Content;
                post.Image = string.IsNullOrEmpty(model.Image) ? "default.jpg" : model.Image;
                post.CategoryId = model.CategoryId;

                _EditorblogPostService.Update(post);

                TempData["Success"] = "Gönderi başarıyla güncellendi!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Güncelleme sırasında hata oluştu: {ex.Message}";
                LoadCategories(model.CategoryId);
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var post = _EditorblogPostService.GetById(id);
            if (post == null)
                return NotFound();

            var model = new EditorBlogPostDTO
            {
                Title = post.Title,
                Content = post.Content,
                Image = post.Image,
                CategoryId = post.CategoryId
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            try
            {
                var post = _EditorblogPostService.GetById(id);

                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (post == null || string.IsNullOrEmpty(userIdString) || post.UserId != int.Parse(userIdString))
                {
                    TempData["Error"] = "Bu gönderiyi silmeye yetkiniz yok!";
                    return RedirectToAction("Index");
                }

                _EditorblogPostService.Delete(id);

                TempData["Success"] = "Gönderi başarıyla silindi!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Gönderi silinemedi! {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // Kategorileri yükleyen yardımcı metot
        private void LoadCategories(int? selectedCategoryId = null)
        {
            var categories = _EditorblogPostService.GetAllCategories() // Bu methodu serviste eklemen lazım, kategorileri enum Status.Active filtreli getiriyor
                .Where(c => c. EntityStatus == Status.Active)
                .Select(c => new { c.Id, c.Name })
                .ToList();

            ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedCategoryId);
        }
    }
}
