using BlogUygulama.Contexts;
using BlogUygulama.Models.Entities;

namespace BlogUygulama.Services
{
    public class AuthorService : GenericService<Author>, IAuthorService
    {
        public AuthorService(AppDbContext context) : base(context)
        {
        }
    }
}
