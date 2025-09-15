using Microsoft.AspNetCore.Mvc;

namespace HelloWorld.Controllers
{
    public class MathController : Controller
    {
        /*
         Kiểu trả về của một ActionMethod
        nó thường trả về IActionResult nhưng không bắt buộc
        Nếu hàm trả về IActionResult thì ASP .net sẽ dựa trên kiểu thực sự của cái cục trả về đó
        mà nó sẽ gợi ý ra các header, các kiểu xử lí tương ứng
        Còn nếu chỉ trả về một object thông thường thì nó chỉ gọi toString ở object đó và trả y xì
        toàn bộ nội dung nguyên mẫu cho client

        9 Kiểu IActionResult đc .net định nghĩa sẳn để trả về

        1. ViewResult
        Trả về View (trang HTML) để render ra trình duyệt.
        Dùng khi: Bạn muốn trả về một trang web. khi return View(); (mấy cái dưới tương tự)

        2. PartialViewResult
        Trả về một partial view (view con).
        Dùng khi: Chỉ cần render một phần giao diện, thường dùng với AJAX.

        3. JsonResult
        Trả về dữ liệu JSON.
        Dùng khi: API hoặc AJAX cần dữ liệu dạng JSON. 
        
        4. ContentResult
        Trả về chuỗi văn bản thuần túy (text, html, xml...).
         
        5. RedirectResult   
        Chuyển hướng đến một URL khác.

        6. RedirectToActionResult
        Chuyển hướng đến một action khác trong controller.

        7. RedirectToRouteResult
        Chuyển hướng dựa trên route name đã định nghĩa.

        8. StatusCodeResult
        Trả về HTTP Status Code.

        9. FileResult
        Trả về file (pdf, image, excel, v.v.) để tải về.
         */
        public IActionResult Sum(int x, int y)
        {
            return Content((x + y).ToString());
        }
    }
} 
