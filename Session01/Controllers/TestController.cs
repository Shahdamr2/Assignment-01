using Microsoft.AspNetCore.Mvc;

namespace Session01.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
