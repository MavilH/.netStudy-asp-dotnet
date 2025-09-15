using Attribute.Models;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Attribute.Controllers
{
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

        
        public IActionResult Contact()
        {   
            return View(123);
        }

        [HttpGet]
        public IActionResult GetMethod()
        {
            _logger.LogInformation("Method : {m}", Request.Method);
            return Content("Hello from GetMethod");
        }

        [HttpPost]
        public IActionResult PostMethod([FromForm] string myParam, [FromHeader] string apiKey)
        {
            _logger.LogInformation("Method : {m}, My Param: {p}, ApiKey={a}", Request.Method, myParam, apiKey);
            return Content($"Hello from PostMethod:");
        }

        [HttpGet]
        public IActionResult Users([FromHeader] string apiKey, [FromServices] IUserRepository userRepository)
        {
            _logger.LogInformation("Method : {m},  ApiKey={a}", Request.Method, apiKey);
            return Content($"Users: {string.Join(",", userRepository.Users)}");
        }
        [HttpPost]
        [Route("/api/users")]
        public IActionResult Users([FromHeader] string apiKey, [FromServices] IUserRepository userRepository, [FromForm]string user)
        {
            _logger.LogInformation("Method : {m},  ApiKey={a}", Request.Method, apiKey);
            ValidateApiKey(apiKey);
            userRepository.Add(user);
            return Ok();
        }

        private void ValidateApiKey(string apiKey)
        {
            try
            {
                if (apiKey == null)
                {
                    throw new ArgumentException(nameof(apiKey));
                }
            }catch(Exception ex)
            {
                Console.WriteLine("Error");
            }
        }




        /*
         Trong một Controller nếu ta viết một hàm public lên Controller đó
        thì hàm đó sẽ tự động đc xem là một Action Method
        nếu muốn hàm đó không được xem là Action Methodd nữa nữa thì thêm [NonAction]
        nếu muốn áp dụng tính chất này cho Controller thì ta thêm thuộc tính [NonController] cho Controller
        và mấy đứa thừa kế từ Controller đó cũng sẽ k dùng đc luôn vì [NonController] có tính kế thừa

        Để chỉ định hàm chỉ xử lí method Get thì ta thêm attribute [HttpGet], tương tự vs Put, Post, Delete, Option, Patch
        cũng có thể thêm nhiều Attribute cùng lúc

        *nhóm From
        Ta dùng để chỉ định nơi mà sẽ lấy tham số đó ra để truyền cho parameter của Action Method 
        [FromHeader], [FromForm] ...

        Route: sẽ cho chúng ta chỉnh lại đường dẫn của action method đó vd [Route("api/users")] và một số tính năng khác sẽ đc dùng rất nhiều
        trong thực tế, sẽ có 1 bài riêng
         */
    }
}
