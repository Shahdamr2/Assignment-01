using Microsoft.AspNetCore.Mvc;
using Session01.Models;

namespace Session01.Controllers
{
    public class ProductController : Controller
    {
        // ACTION METHOD
        [HttpGet]
        //get: baseURL/Product/Index
        public IActionResult Index()
        {
            //<h1>Shahd Amr</h1>
            //ContentResult contentResult = new ContentResult()
            //{
            //    Content = "<h1>Shahd Amr</h1>",
            //    StatusCode = 200,
            //    ContentType = "text/html"
            //};
            return Content("<h1>Shahd Amr</h1>", "text/html");
        }

        [HttpGet]
        public IActionResult GetProduct()
        {
            var product = new List<Product>()
            {
                new Product()
                {
                    Id = 1,
                    Name = "Laptop"
                },
                new Product()
                {
                    Id = 2,
                    Name = "Mobile"
                }
            }; return Json(product);
        }

    }
}
