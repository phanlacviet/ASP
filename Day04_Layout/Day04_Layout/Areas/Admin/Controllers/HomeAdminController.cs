using Microsoft.AspNetCore.Mvc;

namespace Day05_Layout.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeAdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
