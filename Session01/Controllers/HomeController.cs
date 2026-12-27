using Microsoft.AspNetCore.Mvc;
using Session01.Models;
using System.Diagnostics;

namespace Session01.Controllers
{
    // route: /Home/Index
    // http://localhost:5000/Home/Index
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
