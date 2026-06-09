using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogUygulama.Areas.Editör.Controllers
{
    [Area("Editör")]
    [Authorize(Roles = "Admin,Editör")] ///sayfaya kim girebilir rol
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
