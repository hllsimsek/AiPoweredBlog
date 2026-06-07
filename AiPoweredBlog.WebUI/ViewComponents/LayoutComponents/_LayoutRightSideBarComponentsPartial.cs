using Microsoft.AspNetCore.Mvc;

namespace AiPoweredBlog.WebUI.ViewComponents.LayoutComponents
{
    public class _LayoutRightSideBarComponentsPartial : ViewComponent
    {
    public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
