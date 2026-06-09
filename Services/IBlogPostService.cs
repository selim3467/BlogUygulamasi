using BlogUygulama.Areas.Admin.Models.DTOs;
using BlogUygulama.Models.Entities;
using BlogUygulama.Models.Enums;
using System.Collections.Generic;

namespace BlogUygulama.Services
{
    public interface IBlogPostService : IGenericService<BlogPost>
    {
        BlogPost GetByIdWithUser(int id);
        void Delete(int id, bool softDelete = true);
        List<BlogPost> GetAllByUserAndStatus(int userId, PostStatus status);
        List<BlogPost> GetAllWithUser();
        IEnumerable<Category> GetAllCategories();
        IEnumerable<BlogPostListDto> GetAllWithCategory();
        IQueryable<BlogPost> GetAllWithUsersAndComments();

    }
}
