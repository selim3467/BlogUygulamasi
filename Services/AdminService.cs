using BlogUygulama.Contexts;
using BlogUygulama.Models.Entities;

namespace BlogUygulama.Services
{
    public class AdminService : GenericService<Admin>, IAdminService
    {
        public AdminService(AppDbContext context) : base(context)
        {
        }
    }
}
