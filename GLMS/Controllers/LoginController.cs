using Microsoft.AspNetCore.Mvc;

namespace GLMS.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
