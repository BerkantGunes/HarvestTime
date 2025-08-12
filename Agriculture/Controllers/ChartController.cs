using Agriculture.Models;
using Microsoft.AspNetCore.Mvc;

namespace Agriculture.Controllers
{
    public class ChartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult ProductChart()
        {
            List<ProductClass> productClasses = new List<ProductClass>();
            productClasses.Add(new ProductClass
            {
                productname = "Wheat",
                productvalue = 630
            });
            productClasses.Add(new ProductClass
            {
                productname = "Barley",
                productvalue = 840
            });
            productClasses.Add(new ProductClass
            {
                productname = "Corn",
                productvalue = 430
            });
            productClasses.Add(new ProductClass
            {
                productname = "Tea",
                productvalue = 970
            });
            productClasses.Add(new ProductClass
            {
                productname = "Rice",
                productvalue = 1140
            });

            return Json(new { jsonlist = productClasses });
        }
    }
}
