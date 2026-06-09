using BlogUygulama.Areas.Author.Models.DTOs;
using BlogUygulama.Contexts;
using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums;
using BlogUygulama.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace BlogUygulama.Areas.Author.Controllers
{
    [Area("Author")]
    /*[Authorize(Roles = "Author,Admin,Editör,User")]*/ // Admin ve Editör de erişebilir
    public class AuthorBlogPostController : Controller
    {
        private readonly IBlogPostService _blogPostService;
        private readonly ICategoryService _categoryService;
        private readonly UserManager<User> _userManager;
        private readonly AppDbContext _context;
        public AuthorBlogPostController(
            IBlogPostService blogPostService,
            UserManager<User> userManager,
            ICategoryService categoryService,
            AppDbContext context)
        {
            _blogPostService = blogPostService;
            _userManager = userManager;
            _categoryService = categoryService;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                TempData["Error"] = "Oturum süresi dolmuş olabilir.";
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            // Servisi kullanmadan doğrudan context üzerinden veri çekiyoruz
            IQueryable<BlogPost> postsQuery = _context.BlogPosts
                .Include(p => p.Category) // Kategori ilişkisi yüklendi
                .AsQueryable();

            // Admin değilse sadece kendi gönderileri gelsin
            if (!User.IsInRole("Admin"))
            {
                postsQuery = postsQuery.Where(p => p.UserId == user.Id);
            }

            var posts = postsQuery
                .Where(p => p.Show == true && (p.Status == PostStatus.Draft || p.Status == PostStatus.Published))
                .ToList();

            return View(posts);
        }



        public IActionResult MyLikes()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdString))
            {
                TempData["Error"] = "Lütfen giriş yapın.";
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            var userId = int.Parse(userIdString);

            var likedPosts = _context.BlogPosts
                .Where(bp => bp.Likes.Any(l => l.UserId == userId))
                .Include(bp => bp.User)
                .Include(bp => bp.Likes)
                .ToList();

            return View(likedPosts);
        }
        private bool IsAdminOrEditor()
        {
            return User.IsInRole("Admin") || User.IsInRole("Editör");
        }



        [HttpGet]
        public IActionResult Create()
        {
            var categories = _categoryService.GetAll();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(AuthorBlogPostDTO model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(_categoryService.GetAll(), "Id", "Name", model.CategoryId);
                return View(model);
            }

            string uniqueFileName = null;

            if (model.Image != null)
            {
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Posts");
                Directory.CreateDirectory(uploadsFolder);

                string extension = Path.GetExtension(model.Image.FileName);
                uniqueFileName = $"{Guid.NewGuid()}{extension}";
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.Image.CopyToAsync(stream);
                }
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                TempData["Error"] = "Oturum süresi dolmuş olabilir.";
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            try
            {
                var blogPost = new BlogPost
                {
                    Title = model.Title,
                    Content = model.Content,
                    Image = uniqueFileName ?? "default.png",
                    CategoryId = model.CategoryId,
                    UserId = user.Id,
                    Show = true
                };

                _blogPostService.Add(blogPost);

                TempData["Success"] = $"{model.Title} adlı içerik başarıyla eklendi!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Hata oluştu: {ex.Message}";
                ViewBag.Categories = new SelectList(_categoryService.GetAll(), "Id", "Name", model.CategoryId);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, AuthorBlogPostEditDTO model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(_categoryService.GetAll(), "Id", "Name", model.CategoryId);
                return View(model);
            }

            var post = _blogPostService.GetById(id);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (post == null)
            {
                TempData["Error"] = "Gönderi bulunamadı.";
                return RedirectToAction("Index");
            }

            if (!IsAdminOrEditor() && post.UserId != int.Parse(userId))
            {
                TempData["Error"] = "Bu gönderiyi düzenlemeye yetkiniz yok!";
                return RedirectToAction("Index");
            }

            post.Title = model.Title;
            post.Content = model.Content;
            //post.Image = model.Image;
            post.Show = model.Show;
            post.CategoryId = model.CategoryId;
            post.Status = model.Status;

            _blogPostService.Update(post);

            TempData["Success"] = "Gönderi başarıyla güncellendi!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var post = _context.BlogPosts
                .Include(p => p.User)  // Burada User bilgisini dahil ediyoruz
                .FirstOrDefault(p => p.Id == id);

            if (post == null)
            {
                TempData["Error"] = "Gönderi bulunamadı.";
                return RedirectToAction("Index");
            }

            var model = new AuthorBlogPostDTO
            {
                Title = post.Title,
                Content = post.Content,
                ImageFileName = post.Image,
                CategoryId = post.CategoryId,
                Status = post.Status,
                Show = post.Show,
                CreatedDate = post.CreateDate,
                UserEmail = post.User?.Email
            };

            return View(model);
        }



        [HttpGet]
        public IActionResult Delete(int id, string source = "Index")
        {
            try
            {
                var post = _blogPostService.GetById(id);
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (post == null)
                {
                    TempData["Error"] = "Gönderi bulunamadı.";
                    return RedirectToAction(source);
                }

                if (!IsAdminOrEditor() && post.UserId != int.Parse(userId))
                {
                    TempData["Error"] = "Bu gönderiyi silmeye yetkiniz yok!";
                    return RedirectToAction(source);
                }

                _blogPostService.Delete(id); // Soft delete (PostStatus = Passive)

                TempData["Success"] = "Gönderi başarıyla silindi!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Silme işlemi başarısız! {ex.Message}";
            }

            return RedirectToAction(source);
        }



        // Saklanan gönderiler: Show = false ve Status Draft olmayanlar
        [HttpGet]
        public async Task<IActionResult> HiddenPosts()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                TempData["Error"] = "Oturum süresi dolmuş olabilir.";
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            IQueryable<BlogPost> query = _blogPostService.GetAll().AsQueryable();

            // Admin değilse sadece kendi saklanan gönderileri görsün
            if (!User.IsInRole("Admin"))
            {
                query = query.Where(p => p.UserId == user.Id);
            }

            // Show = false ve Status = Draft olan gönderiler saklananlardır
            var hiddenPosts = query
                .Where(p => !p.Show && p.Status == PostStatus.Draft)
                .ToList();

            return View(hiddenPosts);
        }



        // Gönderiyi "Editöre gönder" - Durumu Pending yapar, Show = true
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SendToEditor(int postId)
        {
            var post = _blogPostService.GetById(postId);

            if (post == null)
            {
                TempData["Error"] = "Gönderi bulunamadı.";
                return RedirectToAction("Index");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!IsAdminOrEditor() && post.UserId != int.Parse(userId))
            {
                TempData["Error"] = "Bu işlemi yapmaya yetkiniz yok.";
                return RedirectToAction("Index");
            }

            post.Status = PostStatus.Pending;
            post.Show = true; // Pending ve görünür
            _blogPostService.Update(post);

            TempData["Success"] = "Gönderi Editör kontrolüne gönderildi.";
            return RedirectToAction("Index");
        }

        // Admin ve Editörlerin göreceği Bekleyen gönderiler (Taslaklar)
        [Area("Editör")]
        [Authorize(Roles = "Admin,Editör")]
        public IActionResult PendingPostsForReview()
        {
            var pendingPosts = _blogPostService.GetAll()
                .Where(p => p.Status == PostStatus.Pending && p.Show == true)
                .ToList();

            return View(pendingPosts);
        }

        // Gönderiyi saklar: Show = false, Status = Draft (Sakla butonu için)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult HidePost(int postId)
        {
            var post = _blogPostService.GetById(postId);

            if (post == null)
            {
                TempData["Error"] = "Gönderi bulunamadı.";
                return RedirectToAction("Index");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!IsAdminOrEditor() && post.UserId != int.Parse(userId))
            {
                TempData["Error"] = "Bu işlemi yapmaya yetkiniz yok.";
                return RedirectToAction("Index");
            }

            post.Show = false;
            post.Status = PostStatus.Draft; // Saklandığında draft olarak geri dönsün

            _blogPostService.Update(post);

            TempData["Success"] = "Gönderi saklandı.";
            return RedirectToAction("Index");
        }

        // Gizlenen gönderiyi tekrar görünür yapar
        [HttpGet]
        public IActionResult MakeVisible(int id)
        {
            var post = _blogPostService.GetById(id);

            if (post == null)
            {
                TempData["Error"] = "Gönderi bulunamadı.";
                return RedirectToAction("HiddenPosts");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!IsAdminOrEditor() && post.UserId != int.Parse(userId))
            {
                TempData["Error"] = "Bu işlemi yapmaya yetkiniz yok.";
                return RedirectToAction("HiddenPosts");
            }

            post.Show = true;
            _blogPostService.Update(post);

            TempData["Success"] = "Gönderi görünür yapıldı.";
            return RedirectToAction("HiddenPosts");
        }


        public IActionResult FollowedPosts()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                TempData["Error"] = "Kullanıcı bulunamadı.";
                return RedirectToAction("Index");
            }

            // Takip edilen kullanıcıların ID'lerini al
            var followingIds = _context.UserFollows
                .Where(f => f.FollowerId == userId && f.EntityStatus == Status.Active)
                .Select(f => f.FollowingId)
                .ToList();

            var posts = _blogPostService.GetAllWithUsersAndComments()
                .Where(p => p.Show && p.Status == PostStatus.Published && followingIds.Contains(p.UserId))
                .ToList();

            ViewBag.FollowingIds = followingIds;

            return View(posts);
        }

    }
}

