using System.Diagnostics;
using HelloWorld.Models;
using Microsoft.AspNetCore.Mvc;

namespace HelloWorld.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRepository _repository;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IRepository repository, ILogger<HomeController> logger)
        {
            _repository = repository;
            _logger = logger;

            logger.LogInformation("New");
        }

        //mỗi lần ta gửi một request mới thì sẽ luôn luôn tạo mới một object HomeController mới
        //Ta có thể truyền tham số cho nó để nó khởi tạo thông qua Dependancy Injection
        /*
         Action Method là một phương thức trong Controller 
        được gọi khi người dùng gửi request đến một route tương ứng. 
        Đây chính là “điểm vào” (entry point) để xử lý logic và trả về kết quả cho client.
        Index() Privacy() dưới đây là action method khi người dùng truy cập /home/Index sẽ gọi tới Index()
         */
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
            //View có thể nhận vào một cái String được xem là name của một trang cshtml
            //nếu không truyền thì nó sẽ tìm mặc định vd như Action method là Privacy trong HomeController
            //thì nó sẽ tìm trong thư mục Views -> Home -> Privacy.cshtml
            //Ngoài ra ta cũng có thể truyền object khác cho file cshtml thông qua View()
            }

        //cái id này sẽ đc người dùng gửi lên, thông qua url (query string)
        public IActionResult NewMethod(String id)
        {
            return Content(_repository.TestFunc(id));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
