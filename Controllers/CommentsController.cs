using BlogUygulama.Models.Entities;
using BlogUygulama.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BlogUygulama.Controllers
{
    public class CommentsController : Controller
    {
        private readonly IUserCommentService _commentService;
        private readonly IBlogPostService _blogPostService;

        public CommentsController(IUserCommentService commentService, IBlogPostService blogPostService)
        {
            _commentService = commentService;
            _blogPostService = blogPostService;
        }
        //
        [HttpPost]
        public IActionResult Add(int BlogPostId, string Comment)
        {
            if (string.IsNullOrWhiteSpace(Comment))
            {
                TempData["Error"] = "Yorum boş olamaz!";
                return RedirectToAction("Index", "Home");
            }

            // Yasaklı kelimeler listesi
            var bannedWords = new List<string> { "SALAK", "AMK", "SİKTİR", "OÇ", "GERİZEKALI" };

            if (!string.IsNullOrEmpty(Comment))
            {
                var upperComment = Comment.ToUpper();

                foreach (var word in bannedWords)
                {
                    if (upperComment.Contains(word))
                    {
                        TempData["ErrorMessage"] = "Yorumunuz uygun değil, lütfen daha saygılı olun.";
                        return RedirectToAction("Index", "Home");
                    }
                }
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
                Status = Models.Enums.CommentStatus.Pending,
                UserId = userId
            };

            _commentService.Add(userComment);

            return RedirectToAction("Index", "Home");
        }
    }
}
