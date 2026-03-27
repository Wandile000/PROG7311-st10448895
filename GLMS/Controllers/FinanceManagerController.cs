using Microsoft.AspNetCore.Mvc;

namespace GLMS.Controllers
{
    public class FinanceManagerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
