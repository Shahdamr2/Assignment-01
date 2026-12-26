using Microsoft.AspNetCore.Mvc;
using Session01.Models;

namespace Session01.Controllers
{
    //[Route("Product")]
    public class ProductController : Controller
    {

        // GET: baseurl/product/search =>id =0
        //get: baseurl/product/search/10 => id =10
        // get: baseurl/product/search?id=10 => id =10

        [HttpGet]
        public IActionResult Search([FromQuery]int id,string name)
        {
            return View();
        }


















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
            //    var product = new List<Product>()
            //    {
            //        new Product()
            //        {
            //            Id = 1,
            //            Name = "Laptop"
            //        },
            //        new Product()
            //        {
            //            Id = 2,
            //            Name = "Mobile"
            //        }
        //};
        return View();
    }
        [HttpGet]
        public IActionResult GetProductById(int id)
        {
            //if id<0 BadRequest
            //if id ==0 redirect to Index
            // if id <10 => not found
            if (id < 0)
            {
                return BadRequest();
            }
            else if (id == 0)
            {
                return RedirectToAction(nameof(Index));
            }
            else if (id < 10)
            {
                return NotFound();
            }
            else
            {
               return Json(new Product(){Id = 10,Name = "laptop"});
            }

        }

        

        public IActionResult FileAction()
        {
            var filebytes = System.IO.File.ReadAllBytes("wwwroot/Files/product.pdf");
            return File(filebytes, "application/pdf", "Product.pdf");
        }
        public IActionResult RedirectToLink()
        {
            return Redirect("https://www.google.com");
        }
        //Get baseurl/product/getproductbycode/1

        [HttpGet("ProductCode/{code:int}")]

        public IActionResult GetProductByCode(int code)
        {
            return Json(new Product() { Id = code, Name = "Laptop" });
        }
    }
}
