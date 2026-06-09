using BlogUygulama.Contexts;
using BlogUygulama.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlogUygulama.Services
{
    public class UserCommentService : GenericService<UserComment>, IUserCommentService
    {
        private readonly AppDbContext _context;

        public UserCommentService(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public List<UserComment> GetAllWithUserAndPost()
        {
            return _context.UserComments
                .Include(c => c.User)       // Yorum yapan kullanıcı bilgisi
                .Include(c => c.BlogPost)   // Yorum yapılan blog post bilgisi
                .ToList();
        }
        public UserComment GetByIdWithUserAndPost(int id)
        {
            return _context.UserComments
                .Include(c => c.User)
                .Include(c => c.BlogPost)
                .FirstOrDefault(c => c.Id == id);
        }
    }
}
