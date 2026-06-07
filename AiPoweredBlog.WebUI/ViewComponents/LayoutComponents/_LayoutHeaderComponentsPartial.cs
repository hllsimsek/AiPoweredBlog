using Microsoft.AspNetCore.Mvc;

namespace AiPoweredBlog.WebUI.ViewComponents.LayoutComponents
{
    public class _LayoutHeaderComponentsPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
