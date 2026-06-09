using BlogUygulama.Areas.Admin.Models.DTOs;
using BlogUygulama.Areas.Author.Models.DTOs;
using BlogUygulama.Contexts;
using BlogUygulama.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BlogUygulama.Areas.Author.Controllers
{
    [Area("Author")]
    public class AuthorController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly AppDbContext _context;

        public AuthorController(UserManager<User> userManager, AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> View(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
                return NotFound();

            ViewBag.PostCount = _context.BlogPosts.Count(p => p.UserId == user.Id);
            ViewBag.LikeCount = _context.BlogPostLikes.Count(l => l.UserId == user.Id);
            ViewBag.CommentCount = _context.UserComments.Count(c => c.UserId == user.Id);
            ViewBag.FollowingCount = _context.UserFollows.Count(f => f.FollowerId == user.Id);

            return View(user); // Veya profil view sayfan neyse

        }
    }
}