using BlogUygulama.Contexts;
using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogUygulama.Areas.Author.Controllers
{
    [Area("Author")]
    public class HomeController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly AppDbContext _context;


        public HomeController(UserManager<User> userManager, AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account", new { area = "" });

            var userId = user.Id;

            ViewBag.PostCount = _context.BlogPosts.Count(p => p.UserId == userId && p.Status != PostStatus.Published);
            ViewBag.LikeCount = _context.BlogPostLikes.Count(l => l.UserId == userId);
            ViewBag.CommentCount = _context.UserComments.Count(c => c.UserId == userId);
            ViewBag.FollowingCount = _context.UserFollows.Count(f => f.FollowerId == userId && f.EntityStatus == Status.Active);
            ViewBag.FollowerCount = _context.UserFollows.Count(f => f.FollowingId == userId && f.EntityStatus == Status.Active);

            return View(user);
        }
    }
}
