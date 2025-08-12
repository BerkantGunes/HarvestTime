using Microsoft.AspNetCore.Mvc;

namespace Agriculture.ViewComponents
{
    public class _HeadPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
