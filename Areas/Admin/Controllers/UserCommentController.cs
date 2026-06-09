using BlogUygulama.Areas.Admin.Models.DTOs;
using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums;  // enumlar için using eklendi
using BlogUygulama.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using System.Linq;

namespace BlogUygulama.Areas.Admin.Controllers
{
    [Area("Admin")]
    //[Authorize(Roles = "Admin")]
    public class UserCommentController : Controller
    {
        private readonly IUserCommentService _userCommentService;
        private readonly IBlogPostService _blogPostService;
        private readonly UserManager<User> _userManager;

        public UserCommentController(
            IUserCommentService userCommentService,
            IBlogPostService blogPostService,
            UserManager<User> userManager)
        {
            _userCommentService = userCommentService;
            _blogPostService = blogPostService;
            _userManager = userManager;
        }

        // Index: sadece giriş yapmış kullanıcının yorumları
        [Authorize]
        public IActionResult Index()
        {
            var comments = _userCommentService.GetAllWithUserAndPost();

            return View(comments);
        }

        [HttpPost]
        public IActionResult Add(int BlogPostId, string Comment)
        {
            if (string.IsNullOrWhiteSpace(Comment))
            {
                TempData["Error"] = "Yorum boş olamaz!";
                return RedirectToAction("Index", "Home");
            }

            var blogPost = _blogPostService.GetByIdWithUser(BlogPostId);
            if (blogPost == null)
            {
                TempData["Error"] = "Blog gönderisi bulunamadı!";
                return RedirectToAction("Index", "Home");
            }

            // Kullanıcının ID'sini alıyoruz (int tipinde)
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                TempData["Error"] = "Yorum yapabilmek için giriş yapmalısınız.";
                return RedirectToAction("Index", "Home");
            }

            int userId = int.Parse(userIdClaim.Value);

            var userComment = new UserComment
            {
                BlogPostId = BlogPostId,
                Comment = Comment,
                //Status = Models.Enums.CommentStatus.Pending,
                UserId = userId
            };

            _userCommentService.Add(userComment);

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        //[Authorize(Roles = "Admin,Editör")]
        public IActionResult Create()
        {
            // Sadece yayınlanmış (Published) blog postları aldık
            var activeBlogPosts = _blogPostService.GetAll()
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
                    Status = model.Status  // Burada enum tipli Status kullanılıyor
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

                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userIdString) || comment.UserId != int.Parse(userIdString))
                {
                    TempData["Error"] = "Bu yorumu düzenlemeye yetkiniz yok!";
                    return RedirectToAction("Index");
                }

                var dto = new UserCommentEditDTO
                {
                    Comment = comment.Comment,
                    Status = comment.Status
                };

                // Enum değerlerini dropdown için ViewBag'e aktar
                ViewBag.Statuslar = Enum.GetValues(typeof(CommentStatus))
                                        .Cast<CommentStatus>()
                                        .Select(s => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                                        {
                                            Text = s.ToString(),
                                            Value = ((int)s).ToString(),
                                            Selected = s == comment.Status
                                        }).ToList();

                return View(dto);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Yorum bulunamadı! {ex.Message}";
                return RedirectToAction("Index");
            }
        }


        [HttpPost]
        public IActionResult Edit(int id, UserCommentEditDTO model)
        {
            if (!ModelState.IsValid)
            {
                // Aynı şekilde dropdown değerlerini tekrar ver
                ViewBag.Statuslar = Enum.GetValues(typeof(CommentStatus))
                                        .Cast<CommentStatus>()
                                        .Select(s => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                                        {
                                            Text = s.ToString(),
                                            Value = ((int)s).ToString(),
                                            Selected = s == model.Status
                                        }).ToList();

                return View(model);
            }

            try
            {
                var comment = _userCommentService.GetById(id);

                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userIdString) || comment.UserId != int.Parse(userIdString))
                {
                    TempData["Error"] = "Bu yorumu düzenlemeye yetkiniz yok!";
                    return RedirectToAction("Index");
                }

                comment.Comment = model.Comment;
                comment.Status = model.Status;

                _userCommentService.Update(comment);

                TempData["Success"] = "Yorum başarıyla güncellendi!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException?.Message ?? ex.Message;
                TempData["Error"] = $"Yorum güncellenemedi! {innerMessage}";

                ViewBag.Statuslar = Enum.GetValues(typeof(CommentStatus))
                                        .Cast<CommentStatus>()
                                        .Select(s => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                                        {
                                            Text = s.ToString(),
                                            Value = ((int)s).ToString(),
                                            Selected = s == model.Status
                                        }).ToList();

                return View(model);
            }
        }




        public IActionResult Details(int id)
        {
            var comment = _userCommentService.GetByIdWithUserAndPost(id);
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
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var comment = _userCommentService.GetByIdWithUserAndPost(id);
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
