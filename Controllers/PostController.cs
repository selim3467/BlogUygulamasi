using BlogUygulama.Contexts;
using BlogUygulama.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace BlogUygulama.Controllers
{
    public class PostController : Controller
    {
        private readonly AppDbContext _context;

        public PostController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int? id) // id burada kategori id'si
        {
            IQueryable<BlogPost> query = _context.BlogPosts
                .Include(p => p.User)
                .Include(p => p.UserComments)
                    .ThenInclude(c => c.User)
                .Include(p => p.Likes)
                .Where(p => p.Show && p.Status == Models.Enums.PostStatus.Published);

            if (id.HasValue)
            {
                query = query.Where(p => p.CategoryId == id.Value);
            }

            List<BlogPost> posts = query.ToList();

            return View(posts);
        }
    }
}