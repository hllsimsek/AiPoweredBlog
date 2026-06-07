using Microsoft.AspNetCore.Mvc;

namespace AiPoweredBlog.WebUI.Controllers
{
    public class UILayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
