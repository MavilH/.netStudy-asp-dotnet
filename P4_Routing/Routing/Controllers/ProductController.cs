using Microsoft.AspNetCore.Mvc;
using Routing.Models;
using System.Xml.Linq;

namespace Routing.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        /*
         Để xài hàm này thì ta cần một query string https://localhost:7025/Product/Details?id=123&name=a
        không phù hợp với SEO - Search Engine Optimization
        nếu đúng thì chỉ cần https://localhost:7025/p?id=123&name=a
        ta sẽ setup lại ở file khởi tạo
         */
        [Route("p/{id}/{name}")]
        [Route("Product/Details/{id}/{name}")]
        public IActionResult Details( string id, string name)
        {
            return View(new Product()
            {
                Id = id,
                Name = $"Product Name: {name}"
            });
        }
        [Route("p/{id:int}")]
        public IActionResult Print(int id)
        {
            return View(new Product()
            {
                Id = id.ToString(),
                Name = $"Product Name: {id} (Int)"
            });
        }

        [Route("p/{id}")]
        public IActionResult Print(string id)
        {
            return View(new Product()
            {
                Id = id,
                Name = $"Product Name: {id} (String)"
            });
        }
    }

}
