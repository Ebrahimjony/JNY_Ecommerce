using Microsoft.AspNetCore.Mvc;

namespace JNY_Ecommerce.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult ProductName()
        {
            return Ok("Product Name Api Success");
        }
    }
}
