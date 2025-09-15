using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Routing.Models;

namespace Routing.Controllers
{
    /*
     Với routing ta có thể định nghĩa lại cách mà asp .net tìm kiếm đc một method thông qua request ta gửi lên
     Nếu không tìm thấy thì ctrinh sẽ gửi về mã lỗi 404 Not Found
     Với sự định nghĩa đó ta có thể mapping đc ActionMethod với UIL tương ứng
     */
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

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
