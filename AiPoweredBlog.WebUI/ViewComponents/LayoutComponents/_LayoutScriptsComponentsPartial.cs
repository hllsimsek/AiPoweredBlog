using Microsoft.AspNetCore.Mvc;

namespace AiPoweredBlog.WebUI.ViewComponents.LayoutComponents
{
    public class _LayoutScriptsComponentsPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
