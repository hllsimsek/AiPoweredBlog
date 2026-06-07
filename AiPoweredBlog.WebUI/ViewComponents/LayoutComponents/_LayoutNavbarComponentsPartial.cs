using Microsoft.AspNetCore.Mvc;

namespace AiPoweredBlog.WebUI.ViewComponents.LayoutComponents
{
    public class _LayoutNavbarComponentsPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
