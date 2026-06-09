using BlogUygulama.Areas.Admin.Models.DTOs;
using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums;  // PostStatus ve CommentStatus için
using BlogUygulama.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using System.Linq;
using BlogUygulama.Areas.Editör.Models.DTOs;

namespace BlogUygulama.Areas.Editör.Controllers
{
    [Area("Editör")]
    public class EditorUserCommentController : Controller
    {
        private readonly IUserCommentService _EditoruserCommentService;
        private readonly IBlogPostService _EditorblogPostService;
        private readonly UserManager<User> _EditoruserManager;

        public EditorUserCommentController(
            IUserCommentService userCommentService,
            IBlogPostService blogPostService,
            UserManager<User> userManager)
        {
            _EditoruserCommentService = userCommentService;
            _EditorblogPostService = blogPostService;
            _EditoruserManager = userManager;
        }

        // Index: sadece giriş yapmış kullanıcının yorumları
        public IActionResult Index()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    TempData["Error"] = "Kullanıcı bilgisi alınamadı!";
                    return RedirectToAction("Index", "Home");
                }

                int id = int.Parse(userId);
                var comments = _EditoruserCommentService.GetAll()
                                 .Where(c => c.UserId == id)
                                 .ToList();

                return View(comments);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Yorumlar yüklenemedi: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Editör")]
        public IActionResult Create()
        {
            // Aktif (Published) blog postlarını getiriyoruz, çünkü yorum için postun yayında olması mantıklı
            var activeBlogPosts = _EditorblogPostService.GetAll()
                                   .Where(bp => bp.Status == PostStatus.Published)
                                   .ToList();

            ViewBag.BlogPosts = new SelectList(activeBlogPosts, "Id", "Title");
            return View();
        }

        [HttpPost]
        public IActionResult Create(UserCommentCreateDTO model)
        {
            if (!ModelState.IsValid)
            {
                var activeBlogPosts = _EditorblogPostService.GetAll()
                                       .Where(bp => bp.Status == PostStatus.Published)
                                       .ToList();
                ViewBag.BlogPosts = new SelectList(activeBlogPosts, "Id", "Title", model.BlogPostId);
                return View(model);
            }

            try
            {
                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userIdString))
                {
                    TempData["Error"] = "Kullanıcı bilgisi alınamadı!";
                    return RedirectToAction("Create");
                }
                int userId = int.Parse(userIdString);

                var comment = new UserComment(model.Comment)
                {
                    BlogPostId = model.BlogPostId,
                    UserId = userId,
                    Status = model.Status  // Burada model.Status CommentStatus enumundan olmalı
                };

                _EditoruserCommentService.Add(comment);

                TempData["Success"] = "Yorum başarıyla oluşturuldu!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException?.Message ?? ex.Message;
                TempData["Error"] = $"Yorum oluşturulamadı! {innerMessage}";

                var activeBlogPosts = _EditorblogPostService.GetAll()
                                       .Where(bp => bp.Status == PostStatus.Published)
                                       .ToList();
                ViewBag.BlogPosts = new SelectList(activeBlogPosts, "Id", "Title", model.BlogPostId);

                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            try
            {
                var comment = _EditoruserCommentService.GetById(id);

                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userIdString) || comment.UserId != int.Parse(userIdString))
                {
                    TempData["Error"] = "Bu yorumu düzenlemeye yetkiniz yok!";
                    return RedirectToAction("Index");
                }

                var dto = new EditorUserCommentEditDTO
                {
                    Comment = comment.Comment,
                    BlogPostId = comment.BlogPostId,
                    Status = comment.Status
                };

                var activeBlogPosts = _EditorblogPostService.GetAll()
                                       .Where(bp => bp.Status == PostStatus.Published)
                                       .ToList();
                ViewBag.BlogPosts = new SelectList(activeBlogPosts, "Id", "Title", comment.BlogPostId);

                return View(dto);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Yorum bulunamadı! {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public IActionResult Edit(int id, EditorUserCommentEditDTO model)
        {
            if (!ModelState.IsValid)
            {
                var activeBlogPosts = _EditorblogPostService.GetAll()
                                       .Where(bp => bp.Status == PostStatus.Published)
                                       .ToList();
                ViewBag.BlogPosts = new SelectList(activeBlogPosts, "Id", "Title", model.BlogPostId);
                return View(model);
            }

            try
            {
                var comment = _EditoruserCommentService.GetById(id);

                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userIdString) || comment.UserId != int.Parse(userIdString))
                {
                    TempData["Error"] = "Bu yorumu düzenlemeye yetkiniz yok!";
                    return RedirectToAction("Index");
                }

                comment.Comment = model.Comment;
                comment.BlogPostId = model.BlogPostId;
                comment.Status = model.Status;

                _EditoruserCommentService.Update(comment);

                TempData["Success"] = "Yorum başarıyla güncellendi!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException?.Message ?? ex.Message;
                TempData["Error"] = $"Yorum güncellenemedi! {innerMessage}";

                var activeBlogPosts = _EditorblogPostService.GetAll()
                                       .Where(bp => bp.Status == PostStatus.Published)
                                       .ToList();
                ViewBag.BlogPosts = new SelectList(activeBlogPosts, "Id", "Title", model.BlogPostId);

                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var comment = _EditoruserCommentService.GetByIdWithUserAndPost(id);
            if (comment == null)
            {
                TempData["Error"] = "Yorum bulunamadı!";
                return RedirectToAction("Index");
            }

            var dto = new UserCommentDetailsDTO
            {
                Id = comment.Id,
                Comment = comment.Comment,
                BlogPostId = comment.BlogPostId,
                Status = comment.Status,
                BlogPostTitle = comment.BlogPost?.Title,
                UserName = comment.User?.Name
            };

            return View(dto);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _EditoruserCommentService.Delete(id);
                TempData["Success"] = "Yorum başarıyla silindi!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Yorum silinemedi! {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}
