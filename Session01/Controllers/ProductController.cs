using Microsoft.AspNetCore.Mvc;

namespace Session01.Controllers
{
    public class ProductController : Controller
    {
        // ACTION METHOD
        [HttpGet]
        //get: baseURL/Product/Index
        public ContentResult Index()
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
    }
}
