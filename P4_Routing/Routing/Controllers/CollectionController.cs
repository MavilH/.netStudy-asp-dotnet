using Microsoft.AspNetCore.Mvc;

namespace Routing.Controllers
{
    public class CollectionController : Controller
    {
        public IActionResult Index(string id)
        {
            //return View(id); vì id ở đây có kiểu string nên nếu đễ v thì nó sẽ hiểu là tìm cái view có tên là id đc truyền vào nên sẽ lỗi
            //Cách fix 1
            //return View("Index", id); 

            //Cách fix 2
            return View((object?)id);
            
        }
    }
}
