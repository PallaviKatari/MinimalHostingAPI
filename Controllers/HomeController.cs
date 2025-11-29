using Microsoft.AspNetCore.Mvc;

namespace MinimalHostingDemo.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return Content("Home Page from MVC Controller!");
        }

        public IActionResult Error()
        {
            return Content("Error occurred");
        }
    }
}
