using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogUygulama.Areas.Admin.Controllers
{
    [Area("Admin")]
   [Authorize(Roles = "Admin")] ///sayfaya kim girebilir rol
    public class DashboardController : Controller
    {      
        public IActionResult Index()
        {
            return View();
        }
    }
}
