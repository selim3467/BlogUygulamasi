using BlogUygulama.Areas.Admin.Models.DTOs;
using BlogUygulama.Contexts;
using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace BlogUygulama.Services
{
    public class BlogPostService : GenericService<BlogPost>, IBlogPostService
    {
        private readonly AppDbContext _dbContext;

        public BlogPostService(AppDbContext context) : base(context)
        {
            _dbContext = context;
        }

        public void Delete(int id)
        {
            base.Delete(id, false); // artık fiziksel olarak siler
        }


        public IEnumerable<Category> GetAllCategories()
        {
            return _dbContext.Categories.Where(c => c.EntityStatus == Status.Active).ToList();
        }

        public IEnumerable<BlogPostListDto> GetAllWithCategory()
        {
            return _dbContext.BlogPosts
                .Include(c => c.Category)
                .Include(p => p.User) // UserName için
                .Select(c => new BlogPostListDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Content = c.Content,
                    Image = c.Image,
                    CreateDate = c.CreateDate,
                    DeleteDate = c.DeleteDate,
                    Status = c.Status,
                    CategoryName = c.Category.Name,
                    UserName = c.User.UserName
                });
        }

        public IQueryable<BlogPost> GetAllWithUsersAndComments()
        {
            return _dbContext.BlogPosts
                .Include(p => p.User)
                .Include(p => p.UserComments)
                    .ThenInclude(c => c.User)                    
                .Include(p => p.Likes);
        }

       
    }
}
