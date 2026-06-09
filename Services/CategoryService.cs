using BlogUygulama.Contexts;
using BlogUygulama.Models.Entities;

namespace BlogUygulama.Services
{
    public class CategoryService : GenericService<Category>, ICategoryService
    {
        public CategoryService(AppDbContext context) : base(context)
        {
        }
    }
}
