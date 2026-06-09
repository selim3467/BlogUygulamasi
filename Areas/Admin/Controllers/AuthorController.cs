using System.Security.Claims;
using BlogUygulama.Areas.Admin.Models.DTOs;
using BlogUygulama.Areas.Editör.Models.DTOs;
using BlogUygulama.Contexts;
using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums;
using BlogUygulama.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BlogUygulama.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AuthorController : Controller
    {
        private readonly IBlogPostService _blogPostService;
        private readonly AppDbContext _context;
        private readonly ICategoryService _categoryService;
        private readonly UserManager<User> _userManager;

        public AuthorController(
            IBlogPostService blogPostService,
            AppDbContext context,
            ICategoryService categoryService,
            UserManager<User> userManager)
        {
            _blogPostService = blogPostService;
            _context = context;
            _categoryService = categoryService;
            _userManager = userManager;
        }

        private bool IsAdminOrEditor()
        {
            return User.IsInRole("Admin") || User.IsInRole("Editör");
        }

        public IActionResult Index()
        {
            var posts = _context.BlogPosts
                .Include(p => p.User)
                .Include(p => p.Category)
                .Where(p => p.Status == PostStatus.Published && p.Show)
                .ToList();

            return View(posts);
        }


        public async Task<IActionResult> AuthorDrafts()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out var currentUserId))
            {
                TempData["Error"] = "Kullanıcı bilgisi alınamadı.";
                return RedirectToAction(nameof(Index));
            }

            var draftsQuery = _context.BlogPosts
                .IgnoreQueryFilters()
                .Where(p => p.Show == true && p.Status == PostStatus.Pending);

            if (!IsAdminOrEditor())
            {
                draftsQuery = draftsQuery.Where(p => p.UserId == currentUserId);
            }

            var drafts = await draftsQuery.ToListAsync();

            var model = new AuthorDraftsVM
            {
                Drafts = drafts,
                Message = drafts.Any() ? string.Empty : "Henüz Gönderi bulunmamaktadır."
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveFromDraft(int postId)
        {
            var post = await _context.BlogPosts.IgnoreQueryFilters().FirstOrDefaultAsync(p => p.Id == postId);

            if (post == null)
            {
                TempData["Error"] = "Gönderi bulunamadı.";
                return RedirectToAction(nameof(AuthorDrafts));
            }

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out var currentUserId))
            {
                TempData["Error"] = "Kullanıcı bilgisi alınamadı.";
                return RedirectToAction(nameof(AuthorDrafts));
            }

            if (!IsAdminOrEditor() && post.UserId != currentUserId)
            {
                TempData["Error"] = "Bu işlemi yapmaya yetkiniz yok.";
                return RedirectToAction(nameof(AuthorDrafts));
            }

            post.Status = PostStatus.Published;
            post.Show = true;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Gönderi taslaktan çıkarıldı ve yayına alındı.";
            return RedirectToAction(nameof(AuthorDrafts));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int postId)
        {
            var post = await _context.BlogPosts.IgnoreQueryFilters().FirstOrDefaultAsync(p => p.Id == postId);

            if (post == null)
            {
                TempData["Error"] = "Gönderi bulunamadı.";
                return RedirectToAction(nameof(AuthorDrafts));
            }

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out var currentUserId))
            {
                TempData["Error"] = "Kullanıcı bilgisi alınamadı.";
                return RedirectToAction(nameof(AuthorDrafts));
            }

            if (!IsAdminOrEditor() && post.UserId != currentUserId)
            {
                TempData["Error"] = "Bu işlemi yapmaya yetkiniz yok.";
                return RedirectToAction(nameof(AuthorDrafts));
            }

            try
            {
                _blogPostService.Delete(post.Id, softDelete: false);
                TempData["Success"] = "Taslak başarıyla silindi.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Taslak silinirken hata oluştu: {ex.Message}";
            }

            return RedirectToAction(nameof(AuthorDrafts));
        }

        public IActionResult Details(int id)
        {
            var post = _context.BlogPosts
                               .Include(p => p.User)
                               .Include(p => p.Category)
                               .FirstOrDefault(p => p.Id == id);

            if (post == null || post.Status != PostStatus.Published || !post.Show)
            {
                return NotFound();
            }

            return View(post);
        }


        public IActionResult Edit(int id)
        {
            var post = _blogPostService.GetById(id);
            if (post == null || post.Status != PostStatus.Published || !post.Show)
            {
                TempData["Error"] = "Gönderi bulunamadı veya pasif!";
                return RedirectToAction(nameof(Index));
            }

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out var currentUserId))
            {
                TempData["Error"] = "Kullanıcı bilgisi alınamadı.";
                return RedirectToAction(nameof(Index));
            }

            if (!IsAdminOrEditor() && post.UserId != currentUserId)
            {
                TempData["Error"] = "Bu gönderiyi düzenlemeye yetkiniz yok!";
                return RedirectToAction(nameof(Index));
            }

            var dto = new BlogPostDTO
            {
                Title = post.Title,
                Content = post.Content,
                Image = post.Image,
                CategoryId = post.CategoryId
            };

            var categories = _context.Categories
                .Select(c => new { c.Id, c.Name })
                .ToList();

            ViewBag.Categories = new SelectList(categories, "Id", "Name", dto.CategoryId);

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, BlogPostDTO model)
        {
            if (!ModelState.IsValid)
            {
                var categories = _context.Categories
                    .Select(c => new { c.Id, c.Name })
                    .ToList();

                ViewBag.Categories = new SelectList(categories, "Id", "Name", model.CategoryId);
                return View(model);
            }

            var existing = _blogPostService.GetById(id);
            if (existing == null || existing.Status != PostStatus.Published || !existing.Show)
            {
                TempData["Error"] = "Gönderi bulunamadı veya pasif!";
                return RedirectToAction(nameof(Index));
            }

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out var currentUserId))
            {
                TempData["Error"] = "Kullanıcı bilgisi alınamadı.";
                return RedirectToAction(nameof(Index));
            }

            if (!IsAdminOrEditor() && existing.UserId != currentUserId)
            {
                TempData["Error"] = "Bu gönderiyi düzenlemeye yetkiniz yok!";
                return RedirectToAction(nameof(Index));
            }

            existing.Title = model.Title;
            existing.Content = model.Content;
            existing.Image = model.Image;
            existing.CategoryId = model.CategoryId;

            try
            {
                _blogPostService.Update(existing);
                TempData["Success"] = "Gönderi başarıyla güncellendi!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                var categories = _context.Categories
                    .Select(c => new { c.Id, c.Name })
                    .ToList();

                ViewBag.Categories = new SelectList(categories, "Id", "Name", model.CategoryId);
                TempData["Error"] = $"Güncelleme sırasında hata oluştu: {ex.Message}";
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_categoryService.GetAll(), "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(BlogPostDTO model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(_categoryService.GetAll(), "Id", "Name");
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
                    Image = string.IsNullOrWhiteSpace(model.Image) ? "default.jpg" : model.Image,
                    CategoryId = model.CategoryId,
                    UserId = user.Id,
                    Show = true,
                    Status = PostStatus.Published
                };

                _blogPostService.Add(blogPost);

                TempData["Success"] = $"\"{model.Title}\" adlı gönderi başarıyla yayınlandı.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Bir hata oluştu: {ex.Message}";
                ViewBag.Categories = new SelectList(_categoryService.GetAll(), "Id", "Name");
                return View(model);
            }
        }
    }
}
