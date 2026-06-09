using BlogUygulama.Areas.Editör.Models.DTOs;
using BlogUygulama.Contexts;
using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums; // PostStatus enum
using BlogUygulama.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace BlogUygulama.Areas.Editör.Controllers
{
    [Area("Editör")]
    public class EditorAuthorController : Controller
    {
        private readonly IBlogPostService _blogPostService;
        private readonly AppDbContext _context;

        public EditorAuthorController(IBlogPostService blogPostService, AppDbContext context)
        {
            _blogPostService = blogPostService;
            _context = context;
        }

        private bool IsAdminOrEditor()
        {
            return User.IsInRole("Admin") || User.IsInRole("Editör");
        }

        // Index - sadece Show true ve Status Published olan gönderiler
        public IActionResult Index()
        {
            var posts = _blogPostService.GetAllWithUser()
                .Where(p => p.Status == PostStatus.Published && p.Show)
                .ToList();

            return View(posts);
        }

        // Taslaklar - Show true ve Status Draft veya Pending olan gönderiler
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

        // Taslağı yayımla (taslaktan çıkar)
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

        // Taslağı sil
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

        // Detay görüntüleme - sadece yayımlanmış ve gösterilen gönderiler
        public IActionResult Details(int id)
        {
            var post = _blogPostService.GetByIdWithUser(id);

            if (post == null || post.Status != PostStatus.Published || !post.Show)
            {
                return NotFound();
            }

            return View(post);
        }

        // Edit sayfası - sadece yayımlanmış ve sahibi veya admin/editör erişebilir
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

            var dto = new EditorBlogPostDTO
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
        public IActionResult Edit(int id, EditorBlogPostDTO model)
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

        // Gönderi oluşturma sayfası
        [HttpGet]
        public IActionResult Create()
        {
            var categories = _context.Categories
                .Select(c => new { c.Id, c.Name })
                .ToList();

            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EditorBlogPostDTO model)
        {
            if (!ModelState.IsValid)
            {
                var categories = _context.Categories
                    .Select(c => new { c.Id, c.Name })
                    .ToList();

                ViewBag.Categories = new SelectList(categories, "Id", "Name");
                return View(model);
            }

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out var currentUserId))
            {
                TempData["Error"] = "Kullanıcı bilgisi alınamadı.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var blogPost = new BlogPost
                {
                    Title = model.Title,
                    Content = model.Content,
                    Image = string.IsNullOrEmpty(model.Image) ? "default.jpg" : model.Image,
                    CategoryId = model.CategoryId,
                    UserId = currentUserId,
                    CreateDate = DateTime.Now,
                    Status = PostStatus.Draft,
                    Show = false // Yeni oluşturulan gönderi görünmez (taslak başlangıcı)
                };

                await _context.BlogPosts.AddAsync(blogPost);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Gönderi başarıyla oluşturuldu. Yayına alınmayı bekliyor.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Gönderi eklenirken hata oluştu: {ex.Message}";
                return View(model);
            }
        }
    }
}
