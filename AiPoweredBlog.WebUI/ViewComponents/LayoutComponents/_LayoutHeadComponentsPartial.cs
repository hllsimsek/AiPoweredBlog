using Microsoft.AspNetCore.Mvc;

namespace AiPoweredBlog.WebUI.ViewCompenents.LayoutCompenents
{
    public class _LayoutHeadComponentsPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
