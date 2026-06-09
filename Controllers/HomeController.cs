using BlogUygulama.Contexts;
using BlogUygulama.Models;
using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums;
using BlogUygulama.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;

namespace BlogUygulama.Controllers
{
    public class HomeController : Controller
    {
        private readonly IBlogPostService _blogPostService;
        private readonly AppDbContext _context;

        public HomeController(IBlogPostService blogPostService, AppDbContext context)
        {
            _blogPostService = blogPostService;
            _context = context;
        }

        public IActionResult Index(string filter = "all")
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            List<int> followingIds = new List<int>();
            int userId = 0;

            if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out userId))
            {
                followingIds = _context.UserFollows
                    .Where(f => f.FollowerId == userId && f.EntityStatus == Status.Active)
                    .Select(f => f.FollowingId)
                    .ToList();
            }

            IQueryable<BlogPost> query = _blogPostService.GetAllWithUsersAndComments()
                .Where(p => p.Show && p.Status == PostStatus.Published);

            if (filter == "followed" && userId > 0)
            {
                // Takip edilen kullanýcýlarýn gönderileri
                query = query.Where(p => followingIds.Contains(p.UserId));
            }

            var posts = query.ToList();

            ViewBag.FollowingIds = followingIds;
            ViewBag.Filter = filter;

            return View(posts);
        }



        [HttpPost]
        public IActionResult LikePost(int postId)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                TempData["Error"] = "Beðeni yapmak için giriþ yapmanýz gerekiyor.";
                return RedirectToAction("Index");
            }

            if (!int.TryParse(userIdClaim, out int userId))
            {
                TempData["Error"] = "Geçersiz kullanýcý bilgisi.";
                return RedirectToAction("Index");
            }

            var existingLike = _context.BlogPostLikes
                .FirstOrDefault(l => l.BlogPostId == postId && l.UserId == userId);

            if (existingLike != null)
            {
                _context.BlogPostLikes.Remove(existingLike);
            }
            else
            {
                _context.BlogPostLikes.Add(new BlogPostLike { BlogPostId = postId, UserId = userId });
            }

            try
            {
                _context.SaveChanges();
                TempData["Success"] = "Beðeni iþlemi baþarýyla gerçekleþti.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Beðeni iþlemi baþarýsýz: {ex.Message}";
            }

            return RedirectToAction("Index");
        }
    }
}