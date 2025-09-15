using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace ResourceSharingWeb.Controllers
{
    public class ApiController : Controller
    {

        [EnableCors("Policy7051")]
        public IActionResult Resource()
        {
            return Content("Hello Cors World");
        }
    }
}
