using BlogUygulama.Areas.Admin.Models.DTOs;
using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums;
using BlogUygulama.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using System.Linq;
using System.Threading.Tasks;

namespace BlogUygulama.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Editör")]  // Yetki kontrolü aktif etmek istersen buradaki yorumu kaldır
    public class BlogPostController : Controller
    {
        private readonly IBlogPostService _blogPostService;
        private readonly UserManager<User> _userManager;

        public BlogPostController(IBlogPostService blogPostService, UserManager<User> userManager)
        {
            _blogPostService = blogPostService;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            try
            {
                var posts = _blogPostService.GetAll();
                return View(posts);                
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Gönderiler yüklenemedi!: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            // Status enum değerlerini dropdown olarak verebiliriz (opsiyonel)
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(PostStatus))
                                                     .Cast<PostStatus>()
                                                     .Select(s => new { Id = (int)s, Name = s.ToString() }),
                                             "Id", "Name");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(BlogPostDTO model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(PostStatus))
                                                         .Cast<PostStatus>()
                                                         .Select(s => new { Id = (int)s, Name = s.ToString() }),
                                                 "Id", "Name", model.Status);
                return View(model);
            }

            try
            {
                var user = await _userManager.GetUserAsync(User);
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
                    Show = model.Show,
                    Status = model.Status
                };

                _blogPostService.Add(blogPost);

                TempData["Success"] = $"{model.Title} adlı içerik başarıyla eklendi!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Hata oluştu: {ex.Message}";

                ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(PostStatus))
                                                         .Cast<PostStatus>()
                                                         .Select(s => new { Id = (int)s, Name = s.ToString() }),
                                                 "Id", "Name", model.Status);
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            try
            {
                var post = _blogPostService.GetById(id);
                if (post == null)
                {
                    TempData["Error"] = "Gönderi bulunamadı!";
                    return RedirectToAction("Index");
                }

                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userIdString) || post.UserId != int.Parse(userIdString))
                {
                    TempData["Error"] = "Bu gönderiyi düzenlemeye yetkiniz yok!";
                    return RedirectToAction("Index");
                }

                var model = new BlogPostEditDTO
                {
                    Title = post.Title,
                    Content = post.Content,
                    Image = post.Image,
                    Show = post.Show,
                    CategoryId = post.CategoryId,
                    Status = post.Status
                };

                ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(PostStatus))
                                                         .Cast<PostStatus>()
                                                         .Select(s => new { Id = (int)s, Name = s.ToString() }),
                                                 "Id", "Name", post.Status);

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Gönderi bulunamadı! {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public IActionResult Edit(int id, BlogPostEditDTO model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(PostStatus))
                                                         .Cast<PostStatus>()
                                                         .Select(s => new { Id = (int)s, Name = s.ToString() }),
                                                 "Id", "Name", model.Status);
                return View(model);
            }

            try
            {
                var post = _blogPostService.GetById(id);
                if (post == null)
                {
                    TempData["Error"] = "Gönderi bulunamadı!";
                    return RedirectToAction("Index");
                }

                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userIdString) || post.UserId != int.Parse(userIdString))
                {
                    TempData["Error"] = "Bu gönderiyi düzenlemeye yetkiniz yok!";
                    return RedirectToAction("Index");
                }

                post.Title = model.Title;
                post.Content = model.Content;
                post.Image = model.Image;
                post.Show = model.Show;
                post.CategoryId = model.CategoryId;
                post.Status = model.Status;

                _blogPostService.Update(post);

                TempData["Success"] = "Gönderi başarıyla güncellendi!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException?.Message ?? ex.Message;
                TempData["Error"] = $"Gönderi güncellenemedi! {innerMessage}";

                ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(PostStatus))
                                                         .Cast<PostStatus>()
                                                         .Select(s => new { Id = (int)s, Name = s.ToString() }),
                                                 "Id", "Name", model.Status);

                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var post = _blogPostService.GetById(id);
            if (post == null)
                return NotFound();

            var model = new BlogPostDTO
            {
                Title = post.Title,
                Content = post.Content,
                Image = post.Image,
                CategoryId = post.CategoryId,
                Show = post.Show,
                Status = post.Status
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            try
            {
                _blogPostService.Delete(id);
                TempData["Success"] = "Gönderi başarıyla silindi!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Gönderi silinemedi! {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}
