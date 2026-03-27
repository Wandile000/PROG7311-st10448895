using Microsoft.AspNetCore.Mvc;

namespace GLMS.Controllers
{
    public class ClientController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
