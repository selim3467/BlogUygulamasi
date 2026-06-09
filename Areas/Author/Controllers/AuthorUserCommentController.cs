using BlogUygulama.Areas.Admin.Models.DTOs;
using BlogUygulama.Areas.Author.Models.DTOs;
using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums; // PostStatus ve CommentStatus enum'ları için
using BlogUygulama.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace BlogUygulama.Areas.Author.Controllers
{
    [Area("Author")]
    //[Authorize(Roles = "Author")]
    public class AuthorUserCommentController : Controller
    {
        private readonly IUserCommentService _userCommentService;
        private readonly IBlogPostService _blogPostService;
        private readonly UserManager<User> _userManager;

        public AuthorUserCommentController(
            IUserCommentService userCommentService,
            IBlogPostService blogPostService,
            UserManager<User> userManager)
        {
            _userCommentService = userCommentService;
            _blogPostService = blogPostService;
            _userManager = userManager;
        }

       
        [Authorize]
        public IActionResult Index()
        {
            try
            {
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userIdStr))
                {
                    TempData["Error"] = "Kullanıcı bulunamadı!";
                    return RedirectToAction("Index", "Home");
                }

                int userId = int.Parse(userIdStr);

                var comments = _userCommentService.GetAllWithUserAndPost()
                                  .Where(c => c.UserId == userId)
                                  .Select(c => new AuthorUserCommentDetailsDTO
                                  {
                                      Id = c.Id,
                                      Comment = c.Comment,
                                      UserName = c.User.UserName,
                                      BlogPostTitle = c.BlogPost.Title,
                                      CreateDate = c.CreateDate
                                  }).ToList();

                return View(comments);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Yorumlar alınırken hata oluştu: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }


        [HttpGet]
        public IActionResult Create()
        {
            var activeBlogPosts = _blogPostService.GetAll()
                                     .Where(bp => bp.Status == PostStatus.Published)
                                     .ToList();

            ViewBag.BlogPosts = new SelectList(activeBlogPosts, "Id", "Title");
            return View();
        }

        [HttpPost]
        public IActionResult Create(AuthorUserCommentCreateDTO model)
        {
            if (!ModelState.IsValid)
            {
                var activeBlogPosts = _blogPostService.GetAll()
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
                    Comment = model.Comment,
                    BlogPostId = model.BlogPostId,
                    UserId = userId,
                    Status = model.Status // Enum
                };

                _userCommentService.Add(comment);

                TempData["Success"] = "Yorum başarıyla oluşturuldu!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException?.Message ?? ex.Message;
                TempData["Error"] = $"Yorum oluşturulamadı! {innerMessage}";

                var activeBlogPosts = _blogPostService.GetAll()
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
                var comment = _userCommentService.GetById(id);
                if (comment == null)
                {
                    TempData["Error"] = "Yorum bulunamadı!";
                    return RedirectToAction("Index");
                }

                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userIdString))
                {
                    TempData["Error"] = "Kullanıcı bilgisi alınamadı!";
                    return RedirectToAction("Index");
                }

                int currentUserId = int.Parse(userIdString);

                // Eğer admin değilse, sadece kendi yorumunu düzenleyebilir
                if (!User.IsInRole("Admin") && comment.UserId != currentUserId)
                {
                    TempData["Error"] = "Bu yorumu düzenlemeye yetkiniz yok!";
                    return RedirectToAction("Index");
                }

                var dto = new AuthorUserCommentEditDTO
                {
                    Comment = comment.Comment,
                    BlogPostId = comment.BlogPostId,
                    Status = comment.Status
                };

                var activeBlogPosts = _blogPostService.GetAll()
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
        public IActionResult Edit(int id, AuthorUserCommentEditDTO model)
        {
            if (!ModelState.IsValid)
            {
                var activeBlogPosts = _blogPostService.GetAll()
                                         .Where(bp => bp.Status == PostStatus.Published)
                                         .ToList();
                ViewBag.BlogPosts = new SelectList(activeBlogPosts, "Id", "Title", model.BlogPostId);
                return View(model);
            }

            try
            {
                var comment = _userCommentService.GetById(id);
                if (comment == null)
                {
                    TempData["Error"] = "Yorum bulunamadı!";
                    return RedirectToAction("Index");
                }

                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userIdString))
                {
                    TempData["Error"] = "Kullanıcı bilgisi alınamadı!";
                    return RedirectToAction("Index");
                }
                int currentUserId = int.Parse(userIdString);

                if (!User.IsInRole("Admin") && comment.UserId != currentUserId)
                {
                    TempData["Error"] = "Bu yorumu düzenlemeye yetkiniz yok!";
                    return RedirectToAction("Index");
                }

                comment.Comment = model.Comment;
                comment.BlogPostId = model.BlogPostId;
                comment.Status = model.Status;

                _userCommentService.Update(comment);

                TempData["Success"] = "Yorum başarıyla güncellendi!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException?.Message ?? ex.Message;
                TempData["Error"] = $"Yorum güncellenemedi! {innerMessage}";

                var activeBlogPosts = _blogPostService.GetAll()
                                         .Where(bp => bp.Status == PostStatus.Published)
                                         .ToList();
                ViewBag.BlogPosts = new SelectList(activeBlogPosts, "Id", "Title", model.BlogPostId);

                return View(model);
            }
        }


        [HttpGet]
        public IActionResult Details(int id)
        {
            var comment = _userCommentService.GetByIdWithUserAndPost(id);
            if (comment == null)
            {
                TempData["Error"] = "Yorum bulunamadı!";
                return RedirectToAction("Index");
            }

            var dto = new AuthorUserCommentDetailsDTO
            {
                Id = comment.Id,
                Comment = comment.Comment,
                UserName = comment.User.UserName,
                BlogPostTitle = comment.BlogPost.Title,
                CreateDate = comment.CreateDate,
                Status = comment.Status
            };

            return View(dto);
        }


        [HttpGet]
        public IActionResult Delete(int id)
        {
            try
            {
                var comment = _userCommentService.GetById(id);
                if (comment == null)
                {
                    TempData["Error"] = "Yorum bulunamadı!";
                    return RedirectToAction("Index");
                }

                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userIdString))
                {
                    TempData["Error"] = "Kullanıcı bilgisi alınamadı!";
                    return RedirectToAction("Index");
                }
                int currentUserId = int.Parse(userIdString);

                // Admin değilse ve yorum sahibi değilse silme yetkisi yok
                if (!User.IsInRole("Admin") && comment.UserId != currentUserId)
                {
                    TempData["Error"] = "Bu yorumu silmeye yetkiniz yok!";
                    return RedirectToAction("Index");
                }

                _userCommentService.Delete(id);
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
