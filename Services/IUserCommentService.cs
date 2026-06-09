using BlogUygulama.Models.Entities;

namespace BlogUygulama.Services
{
    public interface IUserCommentService:IGenericService<UserComment>
    {
        List<UserComment> GetAllWithUserAndPost();
        UserComment GetByIdWithUserAndPost(int id);
    }
}
