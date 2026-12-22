using Microsoft.AspNetCore.Mvc;

namespace Session01.Controllers
{
    public class TestController
    {
        public IActionResult Index()
        {
            return new ContentResult
            {
                Content = "Hello World"
            };
        }
    }
}
