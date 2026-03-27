using Microsoft.AspNetCore.Mvc;

namespace GLMS.Controllers
{
    public class SystemsAdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
