using Microsoft.AspNetCore.Mvc;

namespace Agriculture.ViewComponents
{
    public class _NavbarPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
